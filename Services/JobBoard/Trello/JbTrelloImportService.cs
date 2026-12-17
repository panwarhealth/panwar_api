using Microsoft.EntityFrameworkCore;
using Panwar.Api.Data;
using Panwar.Api.Models;

namespace Panwar.Api.Services.JobBoard.Trello;

public class JbTrelloImportService
{
    private const int CardBatch = 400;

    private readonly AppDbContext _context;
    private readonly TrelloApi _trello;
    private readonly Action<string> _log;

    public JbTrelloImportService(AppDbContext context, TrelloApi trello, Action<string> log)
    {
        _context = context;
        _trello = trello;
        _log = log;
    }

    public async Task<(JbTrelloReport Report, List<JbTrelloUpload> Uploads)> ImportAsync(string boardId, bool dryRun, CancellationToken cancellationToken = default)
    {
        var main = await _trello.BoardAsync(boardId, cancellationToken);
        if (main.IdOrganization is null) throw new JbValidationException("That Trello board is not in a workspace");

        var boards = new List<BoardData>();
        foreach (var board in (await _trello.WorkspaceBoardsAsync(main.IdOrganization, cancellationToken)).OrderBy(b => b.Id != main.Id).ThenBy(b => b.Name))
        {
            _log($"Reading {board.Name}");
            var cards = await _trello.CardsAsync(board.Id, cancellationToken);
            if (cards.Count == 0) continue;
            boards.Add(new BoardData(board, board.Id == main.Id, await _trello.ListsAsync(board.Id, cancellationToken), cards,
                await _trello.MembersAsync(board.Id, cancellationToken), await CommentsAsync(board.Id, cards, cancellationToken)));
        }

        var report = new JbTrelloReport { DryRun = dryRun };
        var people = await PeopleAsync(boards, report, cancellationToken);
        var byUsername = people.Values.Where(p => p.Username is not null).GroupBy(p => p.Username!)
            .ToDictionary(g => g.Key, g => (g.First().Id, g.First().FirstName));
        var plan = PlanLists(boards, people, report);
        if (!dryRun) await SaveListsAsync(plan, cancellationToken);

        var jobs = await _context.TsJobs.AsNoTracking().Select(j => new { j.Id, j.Code }).ToListAsync(cancellationToken);
        var jobByCode = jobs.GroupBy(j => j.Code.ToUpperInvariant()).ToDictionary(g => g.Key, g => g.First().Id);
        var takenJobs = (await _context.JbCards.Where(c => c.JobId != null && c.TrelloId == null).Select(c => c.JobId!.Value).ToListAsync(cancellationToken)).ToHashSet();
        var clients = await _context.TsClients.AsNoTracking().Where(c => c.CodePrefix != null).Select(c => new { c.Id, c.CodePrefix }).ToListAsync(cancellationToken);
        var clientByPrefix = clients.GroupBy(c => c.CodePrefix!.ToUpperInvariant()).Where(g => g.Count() == 1).ToDictionary(g => g.Key, g => g.First().Id);
        var jobWinners = JobWinners(boards, plan, jobByCode, takenJobs, report);
        if (!dryRun)
        {
            var linked = await _context.JbCards.IgnoreQueryFilters().AsNoTracking().Where(c => c.TrelloId != null && c.JobId != null)
                .Select(c => new { c.Id, c.TrelloId, c.JobId }).ToListAsync(cancellationToken);
            var moved = linked.Where(c => !jobWinners.TryGetValue(c.TrelloId!, out var winner) || winner != c.JobId).Select(c => c.Id).ToList();
            if (moved.Count > 0)
                await _context.JbCards.IgnoreQueryFilters().Where(c => moved.Contains(c.Id))
                    .ExecuteUpdateAsync(set => set.SetProperty(c => c.JobId, (Guid?)null), cancellationToken);
            _log($"Job links moving to another card: {moved.Count}");
        }
        var staff = await _context.TsPeople.AsNoTracking().Where(p => !p.Archived && !p.IsPlaceholder).Select(p => p.Id).ToListAsync(cancellationToken);
        var importedAt = DateTime.UtcNow;
        var uploads = new List<JbTrelloUpload>();

        foreach (var board in boards)
        {
            var boardReport = new JbTrelloBoardReport
            {
                Name = board.Board.Name,
                TrelloCards = board.Cards.Count,
                TrelloComments = board.Cards.Sum(c => c.Badges?.Comments ?? 0),
                ImportedComments = board.Comments.Count
            };
            report.Boards.Add(boardReport);
            _log($"{(dryRun ? "Checking" : "Saving")} {board.Board.Name}");
            var access = board.Board.Prefs?.PermissionLevel == "private"
                ? board.Members.Select(m => people.GetValueOrDefault(m.Id)?.Id).OfType<Guid>().Distinct().ToList()
                : null;
            var commentsByCard = board.Comments.Where(c => c.Data.Card is not null).GroupBy(c => c.Data.Card!.Id).ToDictionary(g => g.Key, g => g.ToList());
            boardReport.CardsWithCommentGap = board.Cards.Count(c => (c.Badges?.Comments ?? 0) != (commentsByCard.GetValueOrDefault(c.Id)?.Count ?? 0));

            var listPos = board.Lists.ToDictionary(l => l.Id, l => l.Pos);
            var order = board.Cards.OrderBy(c => listPos.GetValueOrDefault(c.IdList ?? "")).ThenBy(c => c.Pos)
                .Select((c, i) => (c.Id, Index: i)).ToDictionary(x => x.Id, x => x.Index);

            foreach (var batch in board.Cards.Chunk(CardBatch))
            {
                var ids = batch.Select(c => c.Id).ToList();
                var existing = dryRun
                    ? new Dictionary<string, JbCard>()
                    : await _context.JbCards.IgnoreQueryFilters().AsSplitQuery()
                        .Include(c => c.Steps).Include(c => c.Comments).Include(c => c.Links).Include(c => c.Access)
                        .Where(c => c.TrelloId != null && ids.Contains(c.TrelloId))
                        .ToDictionaryAsync(c => c.TrelloId!, cancellationToken);

                foreach (var source in batch)
                {
                    var target = plan.Target[source.IdList is { } listId && plan.Target.ContainsKey(listId) ? listId : board.Board.Id];
                    var card = existing.GetValueOrDefault(source.Id);
                    if (card is null)
                    {
                        card = new JbCard { Id = Guid.NewGuid(), Title = "", TrelloId = source.Id, CreatedAt = JbTrelloRules.CreatedAt(source.Id) };
                        if (!dryRun)
                        {
                            _context.JbCards.Add(card);
                            _context.JbCardViews.AddRange(staff.Select(id => new JbCardView { CardId = card.Id, PersonId = id, SeenAt = importedAt }));
                        }
                    }
                    FillCard(card, source, board, target, order[source.Id], jobWinners, clientByPrefix, report);
                    FillSteps(card, source, people, byUsername, report);
                    FillLinks(card, source, uploads, report);
                    FillComments(card, commentsByCard.GetValueOrDefault(source.Id) ?? [], people, byUsername);
                    if (access is not null)
                        foreach (var personId in access.Where(id => card.Access.All(a => a.PersonId != id)))
                            card.Access.Add(new JbCardAccess { CardId = card.Id, PersonId = personId });
                    boardReport.ImportedCards++;
                }
                if (!dryRun)
                {
                    await _context.SaveChangesAsync(cancellationToken);
                    _context.ChangeTracker.Clear();
                }
            }
        }
        return (report, uploads);
    }

    private async Task<List<TrelloComment>> CommentsAsync(string boardId, List<TrelloCard> cards, CancellationToken cancellationToken)
    {
        var comments = await _trello.CommentsAsync(boardId, cancellationToken);
        var counts = comments.Where(c => c.Data.Card is not null).GroupBy(c => c.Data.Card!.Id).ToDictionary(g => g.Key, g => g.Count());
        var known = comments.Select(c => c.Id).ToHashSet();
        foreach (var card in cards.Where(c => (c.Badges?.Comments ?? 0) > counts.GetValueOrDefault(c.Id)))
            comments.AddRange((await _trello.CardCommentsAsync(card.Id, cancellationToken))
                .Where(c => known.Add(c.Id))
                .Select(c => c with { Data = c.Data with { Card = new TrelloRef(card.Id) } }));
        return comments;
    }

    private async Task<Dictionary<string, MatchedPerson>> PeopleAsync(List<BoardData> boards, JbTrelloReport report, CancellationToken cancellationToken)
    {
        var members = new Dictionary<string, TrelloMember>();
        foreach (var m in boards.SelectMany(b => b.Members)) members.TryAdd(m.Id, m);
        foreach (var c in boards.SelectMany(b => b.Comments).Where(c => c.MemberCreator is not null)) members.TryAdd(c.IdMemberCreator, c.MemberCreator!);
        var referenced = boards.SelectMany(b => b.Cards).SelectMany(c => c.Checklists).SelectMany(l => l.CheckItems)
            .Select(i => i.IdMember).OfType<string>().Distinct();
        foreach (var id in referenced.Where(id => !members.ContainsKey(id)).ToList())
            if (await _trello.MemberAsync(id, cancellationToken) is { } member) members[id] = member;
            else report.DeletedTrelloMembers++;

        var staff = await _context.TsPeople.AsNoTracking().Where(p => !p.IsPlaceholder)
            .Select(p => new { p.Id, p.FirstName, p.LastName, p.Archived }).ToListAsync(cancellationToken);
        var matched = new Dictionary<string, MatchedPerson>();
        foreach (var member in members.Values.OrderBy(m => m.FullName))
        {
            var name = (member.FullName ?? "").Trim();
            var parts = name.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            var exact = staff.Where(p => string.Equals($"{p.FirstName} {p.LastName}".Trim(), name, StringComparison.OrdinalIgnoreCase)).ToList();
            var initial = parts.Length == 2 && parts[1].Length == 1
                ? staff.Where(p => string.Equals(p.FirstName, parts[0], StringComparison.OrdinalIgnoreCase)
                    && p.LastName.StartsWith(parts[1], StringComparison.OrdinalIgnoreCase)).ToList()
                : [];
            var pick = (exact.Count > 0 ? exact : initial).OrderBy(p => p.Archived).ToList();
            var person = pick.Count == 1 || (pick.Count > 1 && !pick[0].Archived && pick[1].Archived) ? pick[0] : null;
            report.People.Add(new JbTrelloPersonMatch(member.Username ?? member.Id, name, person is null ? null : $"{person.FirstName} {person.LastName}".Trim()));
            if (person is not null) matched[member.Id] = new MatchedPerson(person.Id, person.FirstName, member.Username?.ToLowerInvariant());
        }
        return matched;
    }

    private ListPlan PlanLists(List<BoardData> boards, Dictionary<string, MatchedPerson> people, JbTrelloReport report)
    {
        var active = _context.TsPeople.AsNoTracking().Where(p => !p.Archived && !p.IsPlaceholder).Select(p => new { p.Id, p.FirstName }).ToList();
        Guid? Owner(string? firstName)
        {
            if (firstName is null) return null;
            var found = active.Where(p => string.Equals(p.FirstName, firstName, StringComparison.OrdinalIgnoreCase)).ToList();
            return found.Count == 1 ? found[0].Id : null;
        }

        var plan = new ListPlan();
        var order = 0;
        foreach (var board in boards)
        {
            if (board.IsMain)
            {
                var lists = board.Lists.OrderBy(l => l.Closed).ThenBy(l => l.Pos).ToList();
                var mainLists = lists.Where(l => !l.Closed && JbTrelloRules.ListOwner(l.Name) is not null)
                    .GroupBy(l => JbTrelloRules.ListOwner(l.Name)!.ToUpperInvariant()).ToDictionary(g => g.Key, g => g.First());
                foreach (var list in lists)
                {
                    var nextWeek = list.Closed ? null : JbTrelloRules.NextWeekOwner(list.Name)?.ToUpperInvariant();
                    if (nextWeek is not null && mainLists.TryGetValue(nextWeek, out var into))
                    {
                        plan.Merges[list.Id] = into.Id;
                        continue;
                    }
                    var personId = list.Closed ? null : Owner(JbTrelloRules.ListOwner(list.Name));
                    plan.Lists.Add(new PlannedList(list.Id, JbTrelloRules.Clip(list.Name.Trim(), 100), personId, order++, list.Closed));
                }
            }
            else
            {
                plan.Lists.Add(new PlannedList(board.Board.Id, JbTrelloRules.Clip(board.Board.Name.Trim(), 100), null, order++, board.Board.Closed));
            }
        }

        foreach (var list in plan.Lists) plan.Target[list.TrelloId] = list;
        foreach (var (from, into) in plan.Merges) plan.Target[from] = plan.Target[into];

        var names = active.ToDictionary(p => p.Id, p => p.FirstName);
        foreach (var board in boards)
            foreach (var group in board.Cards.GroupBy(c => board.IsMain ? c.IdList : board.Board.Id))
            {
                var source = board.IsMain ? board.Lists.FirstOrDefault(l => l.Id == group.Key)?.Name ?? "(missing list)" : board.Board.Name;
                var target = plan.Target.GetValueOrDefault(group.Key ?? "");
                report.Lists.Add(new JbTrelloListPlan(board.Board.Name, source, target?.Name ?? board.Board.Name,
                    target?.PersonId is { } id ? names.GetValueOrDefault(id) : null, target?.Archived ?? false,
                    group.Count(), group.Count(c => !c.Closed)));
            }
        report.OpenCardsInArchivedLists = boards.Where(b => b.IsMain)
            .Sum(b => b.Cards.Count(c => !c.Closed && b.Lists.Any(l => l.Id == c.IdList && l.Closed)));
        return plan;
    }

    private async Task SaveListsAsync(ListPlan plan, CancellationToken cancellationToken)
    {
        var ids = plan.Lists.Select(l => l.TrelloId).ToList();
        var existing = await _context.JbLists.Where(l => l.TrelloId != null && ids.Contains(l.TrelloId)).ToDictionaryAsync(l => l.TrelloId!, cancellationToken);
        var offset = (await _context.JbLists.Where(l => l.TrelloId == null).MaxAsync(l => (int?)l.SortOrder, cancellationToken) ?? -1) + 1;
        foreach (var planned in plan.Lists)
        {
            if (!existing.TryGetValue(planned.TrelloId, out var list))
            {
                list = new JbList { Id = Guid.NewGuid(), Name = planned.Name, TrelloId = planned.TrelloId, CreatedAt = DateTime.UtcNow };
                _context.JbLists.Add(list);
            }
            list.Name = planned.Name;
            list.PersonId = planned.PersonId;
            list.SortOrder = offset + planned.Order;
            list.Archived = planned.Archived;
            planned.Id = list.Id;
        }
        await _context.SaveChangesAsync(cancellationToken);
        _context.ChangeTracker.Clear();
    }

    private static Dictionary<string, Guid> JobWinners(List<BoardData> boards, ListPlan plan, Dictionary<string, Guid> jobByCode,
        HashSet<Guid> takenJobs, JbTrelloReport report)
    {
        var winners = new Dictionary<string, Guid>();
        var coded = boards.SelectMany(b => b.Cards.Select(c => (Card: c, Board: b)))
            .Select(x => (x.Card, x.Board, Code: JbTrelloRules.SplitName(x.Card.Name).Code))
            .Where(x => x.Code is not null && jobByCode.ContainsKey(x.Code))
            .GroupBy(x => x.Code!);
        foreach (var group in coded)
        {
            var jobId = jobByCode[group.Key];
            if (takenJobs.Contains(jobId)) continue;
            var best = group
                .OrderBy(x => x.Card.Closed || x.Board.Board.Closed || (plan.Target.GetValueOrDefault(x.Card.IdList)?.Archived ?? true))
                .ThenByDescending(x => x.Card.DateLastActivity)
                .First();
            winners[best.Card.Id] = jobId;
            if (group.Count() > 1) report.CodesOnSeveralCards++;
        }
        report.CardsLinkedToJobs = winners.Count;
        return winners;
    }

    private static void FillCard(JbCard card, TrelloCard source, BoardData board, PlannedList target, int sortOrder, Dictionary<string, Guid> jobWinners,
        Dictionary<string, Guid> clientByPrefix, JbTrelloReport report)
    {
        var (code, title) = JbTrelloRules.SplitName(source.Name);
        card.ListId = target.Id;
        card.Code = code is null ? null : JbTrelloRules.Clip(code, 40);
        card.Title = JbTrelloRules.Clip(title.Length == 0 ? source.Name : title, 500);
        card.Description = source.Desc ?? "";
        card.JobId = jobWinners.TryGetValue(source.Id, out var jobId) ? jobId : null;
        var prefix = code is null ? null : new string(code.TakeWhile(char.IsLetter).ToArray());
        card.ClientId = card.JobId is null && prefix is not null && clientByPrefix.TryGetValue(prefix, out var clientId) ? clientId : null;
        if (card.JobId is null && card.ClientId is null && !source.Closed && !target.Archived) report.OpenCardsWithoutClient++;
        card.IsTemplate = source.IsTemplate;
        card.IsPrivate = board.Board.Prefs?.PermissionLevel == "private";
        card.Archived = source.Closed || board.Board.Closed || target.Archived;
        card.SortOrder = sortOrder;
        card.UpdatedAt = source.DateLastActivity ?? card.CreatedAt;
        if (source.Checklists.Count > 1) report.CardsWithSeveralChecklists++;
        if (source.IdMembers.Count > 0) report.CardMembersNotImported += source.IdMembers.Count;
    }

    private static void FillSteps(JbCard card, TrelloCard source, Dictionary<string, MatchedPerson> people,
        Dictionary<string, (Guid, string)> byUsername, JbTrelloReport report)
    {
        var items = source.Checklists.OrderBy(l => l.Pos).SelectMany(l => l.CheckItems.OrderBy(i => i.Pos)).ToList();
        var byTrello = card.Steps.Where(s => s.TrelloId is not null).ToDictionary(s => s.TrelloId!);
        var doneAt = source.DateLastActivity ?? card.CreatedAt;
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            if (!byTrello.TryGetValue(item.Id, out var step))
            {
                step = new JbStep { Id = Guid.NewGuid(), CardId = card.Id, Text = "", TrelloId = item.Id };
                card.Steps.Add(step);
            }
            var text = JbTrelloRules.StepText(item.Name, byUsername);
            if (text.Length > 2000) report.StepsShortened++;
            step.Text = JbTrelloRules.Clip(text, 2000);
            step.PersonId = item.IdMember is null ? null : people.GetValueOrDefault(item.IdMember)?.Id;
            if (item.IdMember is not null && step.PersonId is null) report.StepPeopleNotMatched++;
            step.DueDate = item.Due is { } due ? JbTrelloRules.SydneyDate(due) : null;
            var done = item.State == "complete";
            step.DoneAt = done ? step.DoneAt ?? doneAt : null;
            if (!done) step.DoneById = null;
            step.SortOrder = i;
            report.Steps++;
        }
    }

    private static void FillLinks(JbCard card, TrelloCard source, List<JbTrelloUpload> uploads, JbTrelloReport report)
    {
        var byTrello = card.Links.Where(l => l.TrelloId is not null).ToDictionary(l => l.TrelloId!);
        var order = 0;
        foreach (var attachment in source.Attachments.OrderBy(a => a.Pos))
        {
            if (string.IsNullOrWhiteSpace(attachment.Url) || attachment.Url.Length > 2000) continue;
            if (!byTrello.TryGetValue(attachment.Id, out var link))
            {
                link = new JbLink { Id = Guid.NewGuid(), CardId = card.Id, Title = "", Url = "", TrelloId = attachment.Id, CreatedAt = attachment.Date ?? card.CreatedAt };
                card.Links.Add(link);
            }
            link.Title = JbTrelloRules.Clip(string.IsNullOrWhiteSpace(attachment.Name) ? attachment.Url : attachment.Name.Trim(), 300);
            link.Url = attachment.Url;
            link.SortOrder = order++;
            if (attachment.IsUpload)
            {
                link.FileKey = JbTrelloRules.FileKey(attachment.Id, link.Title);
                uploads.Add(new JbTrelloUpload(link.FileKey, attachment.Url, attachment.MimeType, attachment.Bytes ?? 0, !card.Archived));
                report.Files++;
                report.FileBytes += attachment.Bytes ?? 0;
            }
            else report.Links++;
        }
    }

    private static void FillComments(JbCard card, List<TrelloComment> comments, Dictionary<string, MatchedPerson> people,
        Dictionary<string, (Guid, string)> byUsername)
    {
        var byTrello = card.Comments.Where(c => c.TrelloId is not null).ToDictionary(c => c.TrelloId!);
        var links = card.Links.Where(l => l.TrelloId is not null).ToDictionary(l => l.TrelloId!);
        foreach (var source in comments)
        {
            var (linked, urls) = JbTrelloRules.CommentLinks(source.Data.Text ?? "");
            var (text, mentions) = JbTrelloRules.Mentions(linked, byUsername);
            if (!byTrello.TryGetValue(source.Id, out var comment))
            {
                comment = new JbComment { Id = Guid.NewGuid(), CardId = card.Id, Body = "", TrelloId = source.Id };
                card.Comments.Add(comment);
            }
            var author = people.GetValueOrDefault(source.IdMemberCreator);
            comment.PersonId = author?.Id;
            comment.AuthorName = author is null ? JbTrelloRules.Clip(source.MemberCreator?.FullName ?? "Former Trello member", 200) : null;
            comment.Body = text;
            comment.MentionIds = mentions;
            comment.CreatedAt = source.Date;
            comment.EditedAt = source.Data.DateLastEdited;
            for (var i = 0; i < urls.Count; i++)
            {
                var key = $"{source.Id}:{i}";
                if (!links.TryGetValue(key, out var link))
                {
                    link = new JbLink { Id = Guid.NewGuid(), CardId = card.Id, CommentId = comment.Id, Title = "", Url = "", TrelloId = key, CreatedAt = source.Date };
                    card.Links.Add(link);
                }
                link.Title = JbTrelloRules.Clip(urls[i].Title, 300);
                link.Url = urls[i].Url;
                link.SortOrder = i;
            }
        }
    }

    private sealed record BoardData(TrelloBoard Board, bool IsMain, List<TrelloList> Lists, List<TrelloCard> Cards, List<TrelloMember> Members, List<TrelloComment> Comments);

    private sealed record MatchedPerson(Guid Id, string FirstName, string? Username);

    private sealed class PlannedList(string trelloId, string name, Guid? personId, int order, bool archived)
    {
        public string TrelloId { get; } = trelloId;
        public string Name { get; } = name;
        public Guid? PersonId { get; } = personId;
        public int Order { get; } = order;
        public bool Archived { get; } = archived;
        public Guid Id { get; set; } = Guid.NewGuid();
    }

    private sealed class ListPlan
    {
        public List<PlannedList> Lists { get; } = [];
        public Dictionary<string, string> Merges { get; } = [];
        public Dictionary<string, PlannedList> Target { get; } = [];
    }
}

public sealed class JbTrelloReport
{
    public bool DryRun { get; set; }
    public List<JbTrelloBoardReport> Boards { get; } = [];
    public List<JbTrelloPersonMatch> People { get; } = [];
    public List<JbTrelloListPlan> Lists { get; } = [];
    public int Steps { get; set; }
    public int StepsShortened { get; set; }
    public int StepPeopleNotMatched { get; set; }
    public int Links { get; set; }
    public int Files { get; set; }
    public long FileBytes { get; set; }
    public int CardsLinkedToJobs { get; set; }
    public int CodesOnSeveralCards { get; set; }
    public int OpenCardsWithoutClient { get; set; }
    public int OpenCardsInArchivedLists { get; set; }
    public int CardsWithSeveralChecklists { get; set; }
    public int CardMembersNotImported { get; set; }
    public int DeletedTrelloMembers { get; set; }
}

public sealed class JbTrelloBoardReport
{
    public string Name { get; set; } = "";
    public int TrelloCards { get; set; }
    public int ImportedCards { get; set; }
    public int TrelloComments { get; set; }
    public int ImportedComments { get; set; }
    public int CardsWithCommentGap { get; set; }
}

public sealed record JbTrelloUpload(string Key, string Url, string? ContentType, long Bytes, bool OnOpenCard);

public sealed record JbTrelloPersonMatch(string Username, string TrelloName, string? JustinName);

public sealed record JbTrelloListPlan(string Board, string TrelloList, string JobBoardList, string? Person, bool Archived, int Cards, int OpenCards);
