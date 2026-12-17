using Microsoft.EntityFrameworkCore;
using Panwar.Api.Models;

namespace Panwar.Api.Data;

public class AppDbContext : DbContext
{
    // Isolated from PharmaChat and other apps' tables in the same shared panwarhealth-db database.
    public const string SchemaName = "panwar_portals";

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients { get; set; } = null!;
    public DbSet<Brand> Brands { get; set; } = null!;
    public DbSet<Audience> Audiences { get; set; } = null!;
    public DbSet<Publisher> Publishers { get; set; } = null!;
    public DbSet<MetricTemplate> MetricTemplates { get; set; } = null!;
    public DbSet<MetricField> MetricFields { get; set; } = null!;
    public DbSet<PublisherTemplate> PublisherTemplates { get; set; } = null!;
    public DbSet<ClientPublisherBaseline> ClientPublisherBaselines { get; set; } = null!;
    public DbSet<ClientYearSummary> ClientYearSummaries { get; set; } = null!;
    public DbSet<Placement> Placements { get; set; } = null!;
    public DbSet<CpdInvestment> CpdInvestments { get; set; } = null!;
    public DbSet<PlacementKpi> PlacementKpis { get; set; } = null!;
    public DbSet<PlacementActual> PlacementActuals { get; set; } = null!;
    public DbSet<PlacementComment> PlacementComments { get; set; } = null!;
    public DbSet<EducationCourse> EducationCourses { get; set; } = null!;
    public DbSet<EducationCourseStatus> EducationCourseStatuses { get; set; } = null!;
    public DbSet<EducationPage> EducationPages { get; set; } = null!;
    public DbSet<EducationChart> EducationCharts { get; set; } = null!;
    public DbSet<EducationAnnotation> EducationAnnotations { get; set; } = null!;
    public DbSet<EducationAsset> EducationAssets { get; set; } = null!;
    public DbSet<EducationAssetValue> EducationAssetValues { get; set; } = null!;
    public DbSet<UtmLink> UtmLinks { get; set; } = null!;
    public DbSet<UtmLinkClicks> UtmLinkClicks { get; set; } = null!;
    public DbSet<MonthSnapshot> MonthSnapshots { get; set; } = null!;
    public DbSet<AppUser> Users { get; set; } = null!;
    public DbSet<UserClient> UserClients { get; set; } = null!;
    public DbSet<MagicLink> MagicLinks { get; set; } = null!;
    public DbSet<UserRole> UserRoles { get; set; } = null!;
    public DbSet<AuditLog> AuditLogs { get; set; } = null!;
    public DbSet<ReportInvite> ReportInvites { get; set; } = null!;
    public DbSet<InviteEvent> InviteEvents { get; set; } = null!;
    public DbSet<ImportRun> ImportRuns { get; set; } = null!;
    public DbSet<ImportAiCache> ImportAiCaches { get; set; } = null!;
    public DbSet<ImportAiLog> ImportAiLogs { get; set; } = null!;
    public DbSet<ImportNameAlias> ImportNameAliases { get; set; } = null!;
    public DbSet<TrackedLink> TrackedLinks { get; set; } = null!;
    public DbSet<QrCode> QrCodes { get; set; } = null!;
    public DbSet<XmasScore> XmasScores { get; set; } = null!;
    public DbSet<EdmSender> EdmSenders { get; set; } = null!;
    public DbSet<EdmList> EdmLists { get; set; } = null!;
    public DbSet<EdmContact> EdmContacts { get; set; } = null!;
    public DbSet<EdmCampaign> EdmCampaigns { get; set; } = null!;
    public DbSet<Course> Courses { get; set; } = null!;
    public DbSet<CourseAssistantJob> CourseAssistantJobs { get; set; } = null!;
    public DbSet<CourseVersion> CourseVersions { get; set; } = null!;
    public DbSet<CoursePresence> CoursePresences { get; set; } = null!;
    public DbSet<EdmRecipient> EdmRecipients { get; set; } = null!;
    public DbSet<TsClient> TsClients { get; set; } = null!;
    public DbSet<TsTask> TsTasks { get; set; } = null!;
    public DbSet<TsJob> TsJobs { get; set; } = null!;
    public DbSet<TsColorLabel> TsColorLabels { get; set; } = null!;
    public DbSet<TsActivity> TsActivities { get; set; } = null!;
    public DbSet<TsJobTask> TsJobTasks { get; set; } = null!;
    public DbSet<TsJobPerson> TsJobPeople { get; set; } = null!;
    public DbSet<TsPerson> TsPeople { get; set; } = null!;
    public DbSet<TsCapacityChange> TsCapacityChanges { get; set; } = null!;
    public DbSet<TsPublicHoliday> TsPublicHolidays { get; set; } = null!;
    public DbSet<TsEntry> TsEntries { get; set; } = null!;
    public DbSet<TsStar> TsStars { get; set; } = null!;
    public DbSet<TsBooking> TsBookings { get; set; } = null!;
    public DbSet<TsSavedReport> TsSavedReports { get; set; } = null!;
    public DbSet<TsReportSchedule> TsReportSchedules { get; set; } = null!;
    public DbSet<TsPersonManager> TsPersonManagers { get; set; } = null!;

    public DbSet<JbList> JbLists { get; set; } = null!;
    public DbSet<JbCard> JbCards { get; set; } = null!;
    public DbSet<JbCardMirror> JbCardMirrors { get; set; } = null!;
    public DbSet<JbStep> JbSteps { get; set; } = null!;
    public DbSet<JbComment> JbComments { get; set; } = null!;
    public DbSet<JbReaction> JbReactions { get; set; } = null!;
    public DbSet<JbLink> JbLinks { get; set; } = null!;
    public DbSet<JbTag> JbTags { get; set; } = null!;
    public DbSet<JbCardTag> JbCardTags { get; set; } = null!;
    public DbSet<JbCardAccess> JbCardAccess { get; set; } = null!;
    public DbSet<JbCardFollower> JbCardFollowers { get; set; } = null!;
    public DbSet<JbCardView> JbCardViews { get; set; } = null!;
    public DbSet<JbActivity> JbActivities { get; set; } = null!;
    public DbSet<JbNotification> JbNotifications { get; set; } = null!;
    public DbSet<JbNotifySetting> JbNotifySettings { get; set; } = null!;
    public DbSet<JbTemplate> JbTemplates { get; set; } = null!;
    public DbSet<JbTemplateStep> JbTemplateSteps { get; set; } = null!;
    public DbSet<JbPersonSetting> JbPersonSettings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasDefaultSchema(SchemaName);

        ConfigureClient(modelBuilder);
        ConfigureBrand(modelBuilder);
        ConfigureAudience(modelBuilder);
        ConfigurePublisher(modelBuilder);
        ConfigureMetricTemplate(modelBuilder);
        ConfigureMetricField(modelBuilder);
        ConfigurePublisherTemplate(modelBuilder);
        ConfigureClientPublisherBaseline(modelBuilder);
        ConfigureClientYearSummary(modelBuilder);
        ConfigurePlacement(modelBuilder);
        ConfigureCpdInvestment(modelBuilder);
        ConfigureReportInvite(modelBuilder);
        ConfigureInviteEvent(modelBuilder);
        ConfigurePlacementKpi(modelBuilder);
        ConfigurePlacementActual(modelBuilder);
        ConfigurePlacementComment(modelBuilder);
        ConfigureEducationCourse(modelBuilder);
        ConfigureEducationCourseStatus(modelBuilder);
        ConfigureEducationPage(modelBuilder);
        ConfigureEducationChart(modelBuilder);
        ConfigureEducationAnnotation(modelBuilder);
        ConfigureEducationAsset(modelBuilder);
        ConfigureUtmLink(modelBuilder);
        ConfigureUtmLinkClicks(modelBuilder);
        ConfigureMonthSnapshot(modelBuilder);
        ConfigureAppUser(modelBuilder);
        ConfigureUserClient(modelBuilder);
        ConfigureMagicLink(modelBuilder);
        ConfigureUserRole(modelBuilder);
        ConfigureAuditLog(modelBuilder);
        ConfigureImportRun(modelBuilder);
        ConfigureImportAiCache(modelBuilder);
        ConfigureImportAiLog(modelBuilder);
        ConfigureImportNameAlias(modelBuilder);
        ConfigureTrackedLink(modelBuilder);
        ConfigureQrCode(modelBuilder);
        ConfigureXmasScore(modelBuilder);
        ConfigureEdm(modelBuilder);
        ConfigureTimesheets(modelBuilder);
        ConfigureJobBoard(modelBuilder);
    }

    private static void ConfigureTimesheets(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TsClient>(entity =>
        {
            entity.ToTable("ts_client");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CodePrefix).HasMaxLength(10);
            entity.Property(e => e.Color).HasMaxLength(7);
            entity.Property(e => e.LogoUrl).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => e.HarvestId).IsUnique();
        });

        modelBuilder.Entity<TsTask>(entity =>
        {
            entity.ToTable("ts_task");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => e.HarvestId).IsUnique();
        });

        modelBuilder.Entity<TsActivity>(entity =>
        {
            entity.ToTable("ts_activity");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Kind).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.Hours).HasPrecision(6, 2);
            entity.Property(e => e.HoursBefore).HasPrecision(6, 2);
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.PerformedBy).WithMany().HasForeignKey(e => e.PerformedById).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Job).WithMany().HasForeignKey(e => e.JobId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.FromJob).WithMany().HasForeignKey(e => e.FromJobId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Task).WithMany().HasForeignKey(e => e.TaskId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.At);
        });

        modelBuilder.Entity<TsColorLabel>(entity =>
        {
            entity.ToTable("ts_color_label");
            entity.HasKey(e => e.Key);
            entity.Property(e => e.Key).HasMaxLength(16);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(40);
            entity.HasData(
                new TsColorLabel { Key = "red", Name = "Reckitt", SortOrder = 1 },
                new TsColorLabel { Key = "orange", Name = "orange", SortOrder = 2 },
                new TsColorLabel { Key = "magenta", Name = "magenta", SortOrder = 3 },
                new TsColorLabel { Key = "purple", Name = "purple", SortOrder = 4 },
                new TsColorLabel { Key = "blue", Name = "blue", SortOrder = 5 },
                new TsColorLabel { Key = "aqua", Name = "aqua", SortOrder = 6 },
                new TsColorLabel { Key = "green", Name = "green", SortOrder = 7 },
                new TsColorLabel { Key = "gray", Name = "gray", SortOrder = 8 },
                new TsColorLabel { Key = "black", Name = "black", SortOrder = 9 });
        });

        modelBuilder.Entity<TsJob>(entity =>
        {
            entity.ToTable("ts_job");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(40);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(300);
            entity.Property(e => e.TrelloCardUrl).HasMaxLength(500);
            entity.Property(e => e.QuoteNumber).HasMaxLength(60);
            entity.Property(e => e.PoNumber).HasMaxLength(60);
            entity.Property(e => e.InvoiceNumber).HasMaxLength(60);
            entity.Property(e => e.Color).HasMaxLength(16);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Client).WithMany(c => c.Jobs).HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => e.Code);
            entity.HasIndex(e => e.HarvestId).IsUnique();
        });

        modelBuilder.Entity<TsJobTask>(entity =>
        {
            entity.ToTable("ts_job_task");
            entity.HasKey(e => new { e.JobId, e.TaskId });
            entity.Property(e => e.BudgetHours).HasPrecision(9, 2);
            entity.HasOne(e => e.Job).WithMany(j => j.Tasks).HasForeignKey(e => e.JobId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Task).WithMany().HasForeignKey(e => e.TaskId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TsJobPerson>(entity =>
        {
            entity.ToTable("ts_job_person");
            entity.HasKey(e => new { e.JobId, e.PersonId });
            entity.HasOne(e => e.Job).WithMany(j => j.People).HasForeignKey(e => e.JobId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TsPerson>(entity =>
        {
            entity.ToTable("ts_person");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(254);
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.DayHours).HasColumnType("numeric(5,2)[]");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.HarvestId).IsUnique();
            entity.HasIndex(e => e.ForecastId).IsUnique();
            entity.Property(e => e.CalendarToken).HasMaxLength(64);
            entity.HasIndex(e => e.CalendarToken).IsUnique();
            entity.Property(e => e.HolidayState).HasMaxLength(3);
        });

        modelBuilder.Entity<TsPublicHoliday>(entity =>
        {
            entity.ToTable("ts_public_holiday");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.State).IsRequired().HasMaxLength(3);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => new { e.State, e.Date }).IsUnique();
        });

        modelBuilder.Entity<TsCapacityChange>(entity =>
        {
            entity.ToTable("ts_capacity_change");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Hours).HasPrecision(5, 2);
            entity.Property(e => e.Note).HasMaxLength(200);
            entity.HasOne(e => e.Person).WithMany(p => p.CapacityChanges).HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.PersonId, e.Date }).IsUnique();
        });

        modelBuilder.Entity<TsEntry>(entity =>
        {
            entity.ToTable("ts_entry");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Hours).HasPrecision(9, 2);
            entity.Property(e => e.Notes).IsRequired().HasMaxLength(4000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Job).WithMany().HasForeignKey(e => e.JobId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Task).WithMany().HasForeignKey(e => e.TaskId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.PersonId, e.Date });
            entity.HasIndex(e => new { e.JobId, e.Date });
            entity.HasIndex(e => e.Date);
            entity.HasIndex(e => e.HarvestId).IsUnique();
        });

        modelBuilder.Entity<TsStar>(entity =>
        {
            entity.ToTable("ts_star");
            entity.HasKey(e => new { e.PersonId, e.JobId, e.TaskId });
            entity.HasOne<TsPerson>().WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Job).WithMany().HasForeignKey(e => e.JobId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Task).WithMany().HasForeignKey(e => e.TaskId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TsBooking>(entity =>
        {
            entity.ToTable("ts_booking");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.HoursPerDay).HasPrecision(7, 4);
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Job).WithMany().HasForeignKey(e => e.JobId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Task).WithMany().HasForeignKey(e => e.TaskId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.UpdatedBy).WithMany().HasForeignKey(e => e.UpdatedById).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.StartDate, e.EndDate });
            entity.HasIndex(e => e.RepeatSetId);
            entity.HasIndex(e => e.ForecastId).IsUnique();
        });

        modelBuilder.Entity<TsPersonManager>(entity =>
        {
            entity.ToTable("ts_person_manager");
            entity.HasKey(e => new { e.ManagerId, e.PersonId });
            entity.HasOne(e => e.Manager).WithMany(p => p.Manages).HasForeignKey(e => e.ManagerId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TsSavedReport>(entity =>
        {
            entity.ToTable("ts_saved_report");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Query).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TsReportSchedule>(entity =>
        {
            entity.ToTable("ts_report_schedule");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Frequency).HasConversion<int>();
            entity.Property(e => e.Format).HasConversion<int>();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => e.NextSendAt);
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
        });
    }


    private static void ConfigureJobBoard(ModelBuilder modelBuilder)
    {
        foreach (var type in new[]
        {
            typeof(JbList), typeof(JbCard), typeof(JbStep), typeof(JbComment), typeof(JbLink), typeof(JbTag),
            typeof(JbActivity), typeof(JbNotification), typeof(JbTemplate), typeof(JbTemplateStep)
        })
            modelBuilder.Entity(type).Property(nameof(JbCard.Id)).ValueGeneratedNever();

        modelBuilder.Entity<JbList>(entity =>
        {
            entity.ToTable("jb_list");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.TrelloId).HasMaxLength(32);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => e.TrelloId).IsUnique();
        });

        modelBuilder.Entity<JbCard>(entity =>
        {
            entity.ToTable("jb_card");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(40);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Description).IsRequired();
            entity.Property(e => e.TrelloId).HasMaxLength(32);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.List).WithMany(l => l.Cards).HasForeignKey(e => e.ListId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Client).WithMany().HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Job).WithMany().HasForeignKey(e => e.JobId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.CreatedBy).WithMany().HasForeignKey(e => e.CreatedById).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.DeletedBy).WithMany().HasForeignKey(e => e.DeletedById).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.ListId, e.SortOrder });
            entity.HasIndex(e => e.JobId).IsUnique().HasFilter("\"DeletedAt\" IS NULL");
            entity.HasQueryFilter(e => e.DeletedAt == null);
            entity.HasIndex(e => e.TrelloId).IsUnique();
        });

        modelBuilder.Entity<JbCardMirror>(entity =>
        {
            entity.ToTable("jb_card_mirror");
            entity.HasKey(e => new { e.CardId, e.ListId });
            entity.HasOne(e => e.Card).WithMany(c => c.Mirrors).HasForeignKey(e => e.CardId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.List).WithMany().HasForeignKey(e => e.ListId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<JbStep>(entity =>
        {
            entity.ToTable("jb_step");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Text).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.TrelloId).HasMaxLength(32);
            entity.HasOne(e => e.Card).WithMany(c => c.Steps).HasForeignKey(e => e.CardId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.DoneBy).WithMany().HasForeignKey(e => e.DoneById).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.CardId, e.SortOrder });
            entity.HasIndex(e => new { e.PersonId, e.DueDate });
            entity.HasIndex(e => e.DueDate);
            entity.HasIndex(e => e.TrelloId).IsUnique();
        });

        modelBuilder.Entity<JbComment>(entity =>
        {
            entity.ToTable("jb_comment");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.AuthorName).HasMaxLength(200);
            entity.Property(e => e.Body).IsRequired();
            entity.Property(e => e.TrelloId).HasMaxLength(32);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Card).WithMany(c => c.Comments).HasForeignKey(e => e.CardId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.CardId, e.CreatedAt });
            entity.HasIndex(e => e.TrelloId).IsUnique();
        });

        modelBuilder.Entity<JbReaction>(entity =>
        {
            entity.ToTable("jb_reaction");
            entity.HasKey(e => new { e.CommentId, e.PersonId, e.Emoji });
            entity.Property(e => e.Emoji).HasMaxLength(16);
            entity.HasOne(e => e.Comment).WithMany(c => c.Reactions).HasForeignKey(e => e.CommentId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<JbLink>(entity =>
        {
            entity.ToTable("jb_link");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Url).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.FileKey).HasMaxLength(400);
            entity.Property(e => e.TrelloId).HasMaxLength(32);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Card).WithMany(c => c.Links).HasForeignKey(e => e.CardId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Comment).WithMany(c => c.Attachments).HasForeignKey(e => e.CommentId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.CardId);
            entity.HasIndex(e => e.TrelloId).IsUnique();
        });

        modelBuilder.Entity<JbTag>(entity =>
        {
            entity.ToTable("jb_tag");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(60);
            entity.HasIndex(e => e.Name).IsUnique();
        });

        modelBuilder.Entity<JbCardTag>(entity =>
        {
            entity.ToTable("jb_card_tag");
            entity.HasKey(e => new { e.CardId, e.TagId });
            entity.HasOne(e => e.Card).WithMany(c => c.Tags).HasForeignKey(e => e.CardId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Tag).WithMany(t => t.Cards).HasForeignKey(e => e.TagId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.TagId);
        });

        modelBuilder.Entity<JbCardAccess>(entity =>
        {
            entity.ToTable("jb_card_access");
            entity.HasKey(e => new { e.CardId, e.PersonId });
            entity.HasOne(e => e.Card).WithMany(c => c.Access).HasForeignKey(e => e.CardId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.PersonId);
        });

        modelBuilder.Entity<JbCardFollower>(entity =>
        {
            entity.ToTable("jb_card_follower");
            entity.HasKey(e => new { e.CardId, e.PersonId });
            entity.HasOne(e => e.Card).WithMany(c => c.Followers).HasForeignKey(e => e.CardId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.PersonId);
        });

        modelBuilder.Entity<JbCardView>(entity =>
        {
            entity.ToTable("jb_card_view");
            entity.HasKey(e => new { e.CardId, e.PersonId });
            entity.HasOne(e => e.Card).WithMany().HasForeignKey(e => e.CardId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<TsPerson>().WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.PersonId);
        });

        modelBuilder.Entity<JbActivity>(entity =>
        {
            entity.ToTable("jb_activity");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Kind).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.CardLabel).IsRequired().HasMaxLength(560);
            entity.Property(e => e.Text).IsRequired().HasMaxLength(1000);
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Card).WithMany().HasForeignKey(e => e.CardId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.At, e.Id }).IsDescending();
            entity.HasIndex(e => new { e.CardId, e.At });
        });

        modelBuilder.Entity<JbNotification>(entity =>
        {
            entity.ToTable("jb_notification");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Kind).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.Text).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Person).WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Actor).WithMany().HasForeignKey(e => e.ActorId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Card).WithMany().HasForeignKey(e => e.CardId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.PersonId, e.CreatedAt });
            entity.HasIndex(e => new { e.StepId, e.PersonId, e.ReminderOn }).IsUnique();
            entity.HasIndex(e => e.CreatedAt).HasFilter("\"Email\" AND \"ReadAt\" IS NULL AND \"EmailedAt\" IS NULL");
        });

        modelBuilder.Entity<JbNotifySetting>(entity =>
        {
            entity.ToTable("jb_notify_setting");
            entity.HasKey(e => new { e.PersonId, e.Kind });
            entity.Property(e => e.Kind).HasConversion<string>().HasMaxLength(20);
            entity.HasOne<TsPerson>().WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<JbTemplate>(entity =>
        {
            entity.ToTable("jb_template");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.CreatedBy).WithMany().HasForeignKey(e => e.CreatedById).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<JbTemplateStep>(entity =>
        {
            entity.ToTable("jb_template_step");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Text).IsRequired().HasMaxLength(2000);
            entity.HasOne(e => e.Template).WithMany(t => t.Steps).HasForeignKey(e => e.TemplateId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.TemplateId, e.SortOrder });
        });

        modelBuilder.Entity<JbPersonSetting>(entity =>
        {
            entity.ToTable("jb_person_setting");
            entity.HasKey(e => e.PersonId);
            entity.Property(e => e.Look).HasConversion<string>().HasMaxLength(20);
            entity.Property(e => e.CalendarToken).HasMaxLength(64);
            entity.HasOne<TsPerson>().WithMany().HasForeignKey(e => e.PersonId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.CalendarToken).IsUnique();
        });
    }

    private static void ConfigureEdm(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EdmSender>(entity =>
        {
            entity.ToTable("edm_sender");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.FromAddress).IsRequired().HasMaxLength(254);
            entity.Property(e => e.ReplyTo).HasMaxLength(254);
            entity.Property(e => e.BrandColour).IsRequired().HasMaxLength(7);
            entity.Property(e => e.LogoUrl).HasMaxLength(1000);
            entity.Property(e => e.FooterText).IsRequired().HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => e.FromAddress).IsUnique();
        });

        modelBuilder.Entity<EdmList>(entity =>
        {
            entity.ToTable("edm_list");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Kind).HasConversion<int>();
            entity.Property(e => e.SyncSource).HasConversion<int?>();
            entity.Property(e => e.LastSyncError).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Sender).WithMany().HasForeignKey(e => e.SenderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Creator).WithMany().HasForeignKey(e => e.CreatedBy).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => e.SyncSource).IsUnique().HasFilter("\"SyncSource\" IS NOT NULL");
        });

        modelBuilder.Entity<EdmContact>(entity =>
        {
            entity.ToTable("edm_contact");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(254);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.ExternalId).HasMaxLength(100);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.List).WithMany(l => l.Contacts).HasForeignKey(e => e.ListId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.ListId, e.Email }).IsUnique();
            entity.HasIndex(e => e.Email);
        });

        modelBuilder.Entity<EdmCampaign>(entity =>
        {
            entity.ToTable("edm_campaign");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CampaignCode).HasMaxLength(40);
            entity.Property(e => e.FromName).HasMaxLength(100);
            entity.Property(e => e.Subject).HasMaxLength(250);
            entity.Property(e => e.PreviewText).HasMaxLength(250);
            entity.Property(e => e.SourceFileName).HasMaxLength(255);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.List).WithMany().HasForeignKey(e => e.ListId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Sender).WithMany().HasForeignKey(e => e.SenderId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Creator).WithMany().HasForeignKey(e => e.CreatedBy).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.SentByUser).WithMany().HasForeignKey(e => e.SentBy).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.Status, e.ScheduledFor });
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.ToTable("course");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Content).IsRequired().HasColumnType("jsonb");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Creator).WithMany().HasForeignKey(e => e.CreatedBy).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Updater).WithMany().HasForeignKey(e => e.UpdatedBy).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => e.UpdatedAt);
        });

        modelBuilder.Entity<CourseVersion>(entity =>
        {
            entity.ToTable("course_version");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Content).IsRequired().HasColumnType("jsonb");
            entity.HasOne(e => e.Course).WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Saver).WithMany().HasForeignKey(e => e.SavedBy).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.CourseId, e.SavedAt });
        });

        modelBuilder.Entity<CoursePresence>(entity =>
        {
            entity.ToTable("course_presence");
            entity.HasKey(e => new { e.CourseId, e.UserId });
            entity.Property(e => e.PageId).HasMaxLength(100);
            entity.HasOne(e => e.Course).WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CourseAssistantJob>(entity =>
        {
            entity.ToTable("course_assistant_job");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Reply).HasColumnType("jsonb");
            entity.HasIndex(e => e.CreatedAt);
        });

        modelBuilder.Entity<EdmRecipient>(entity =>
        {
            entity.ToTable("edm_recipient");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(254);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.MessageId).HasMaxLength(100);
            entity.Property(e => e.Error).HasMaxLength(500);
            entity.HasOne(e => e.Campaign).WithMany(c => c.Recipients).HasForeignKey(e => e.CampaignId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Contact).WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => new { e.CampaignId, e.Email }).IsUnique();
            entity.HasIndex(e => new { e.CampaignId, e.Status });
            entity.HasIndex(e => e.MessageId);
        });
    }

    private static void ConfigureTrackedLink(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TrackedLink>(entity =>
        {
            entity.ToTable("tracked_link");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DestinationUrl).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.CampaignId).IsRequired().HasMaxLength(40);
            entity.Property(e => e.ClientName).HasMaxLength(200);
            entity.Property(e => e.Source).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Medium).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Content).HasMaxLength(50);
            entity.Property(e => e.Url).IsRequired().HasMaxLength(2500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Creator).WithMany().HasForeignKey(e => e.CreatedBy).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => e.CampaignId);
        });
    }

    private static void ConfigureQrCode(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<QrCode>(entity =>
        {
            entity.ToTable("qr_code");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Url).IsRequired().HasMaxLength(2500);
            entity.Property(e => e.Foreground).IsRequired().HasMaxLength(7);
            entity.Property(e => e.Background).IsRequired().HasMaxLength(7);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Creator).WithMany().HasForeignKey(e => e.CreatedBy).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureXmasScore(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<XmasScore>(entity =>
        {
            entity.ToTable("xmas_score");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(3);
            entity.HasIndex(e => e.Score);
        });
    }

    private static void ConfigureClient(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.ToTable("client");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LogoUrl).HasMaxLength(500);
            entity.Property(e => e.PrimaryColor).HasMaxLength(20);
            entity.Property(e => e.AccentColor).HasMaxLength(20);
            entity.Property(e => e.ShowBrandMonthlyChart).HasDefaultValue(true);
            entity.Property(e => e.ShowPublisherChart).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => e.Slug).IsUnique().HasFilter("\"DeletedAt\" IS NULL");
            entity.HasQueryFilter(e => e.DeletedAt == null);
        });
    }

    private static void ConfigureBrand(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Brand>(entity =>
        {
            entity.ToTable("brand");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Color).HasMaxLength(16);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Client).WithMany(c => c.Brands).HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.ClientId, e.Slug }).IsUnique();
        });
    }

    private static void ConfigureAudience(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Audience>(entity =>
        {
            entity.ToTable("audience");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Client).WithMany(c => c.Audiences).HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.ClientId, e.Slug }).IsUnique();
        });
    }

    private static void ConfigurePublisher(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.ToTable("publisher");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Website).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => e.Slug).IsUnique();
        });
    }

    private static void ConfigureMetricTemplate(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MetricTemplate>(entity =>
        {
            entity.ToTable("metric_template");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasConversion<int>();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Code).IsUnique();
        });
    }

    private static void ConfigureMetricField(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MetricField>(entity =>
        {
            entity.ToTable("metric_field");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Label).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Unit).HasMaxLength(20);
            entity.Property(e => e.CalcFormula).HasMaxLength(200);
            entity.HasOne(e => e.Template).WithMany(t => t.Fields).HasForeignKey(e => e.TemplateId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.TemplateId, e.Key }).IsUnique();
        });
    }

    private static void ConfigurePublisherTemplate(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PublisherTemplate>(entity =>
        {
            entity.ToTable("publisher_template");
            entity.HasKey(e => new { e.PublisherId, e.TemplateId });
            entity.HasOne(e => e.Publisher).WithMany(p => p.PublisherTemplates).HasForeignKey(e => e.PublisherId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Template).WithMany(t => t.PublisherTemplates).HasForeignKey(e => e.TemplateId).OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureClientPublisherBaseline(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClientPublisherBaseline>(entity =>
        {
            entity.ToTable("client_publisher_baseline");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MetricKey).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Value).HasColumnType("numeric(18,4)");
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Client).WithMany().HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Publisher).WithMany(p => p.ClientPublisherBaselines).HasForeignKey(e => e.PublisherId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Template).WithMany().HasForeignKey(e => e.TemplateId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.ClientId, e.PublisherId, e.TemplateId, e.MetricKey, e.Year }).IsUnique();
        });
    }

    private static void ConfigureClientYearSummary(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ClientYearSummary>(entity =>
        {
            entity.ToTable("client_year_summary");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Text).IsRequired();
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Client).WithMany().HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.ClientId, e.Year }).IsUnique();
        });
    }

    private static void ConfigurePlacement(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Placement>(entity =>
        {
            entity.ToTable("placement");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Objective).HasConversion<int>();
            entity.Property(e => e.EdmSubcategory).HasConversion<int>();
            entity.Property(e => e.EducationSubcategory).HasConversion<int>();
            entity.Property(e => e.OsCode).HasMaxLength(200);
            entity.Property(e => e.ArtworkUrl).HasMaxLength(500);
            entity.Property(e => e.MediaCost).HasColumnType("numeric(12,2)");
            entity.Property(e => e.PlannedMediaCost).HasColumnType("numeric(12,2)");
            entity.Property(e => e.Circulation).HasColumnType("numeric(12,2)");
            entity.Property(e => e.LiveMonths).HasColumnType("integer[]");
            entity.Property(e => e.SendDates).HasColumnType("date[]");
            entity.Property(e => e.Year);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Brand).WithMany(b => b.Placements).HasForeignKey(e => e.BrandId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Audience).WithMany(a => a.Placements).HasForeignKey(e => e.AudienceId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Publisher).WithMany(p => p.Placements).HasForeignKey(e => e.PublisherId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Template).WithMany(t => t.Placements).HasForeignKey(e => e.TemplateId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.TargetCourse).WithMany().HasForeignKey(e => e.TargetCourseId).OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.BrandId);
            entity.HasIndex(e => e.AudienceId);
            entity.HasIndex(e => e.PublisherId);
            entity.HasIndex(e => e.OsCode);
            entity.HasIndex(e => new { e.BrandId, e.AudienceId, e.Year });
        });
    }

    private static void ConfigureCpdInvestment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CpdInvestment>(entity =>
        {
            entity.ToTable("cpd_investment");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Format).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Cost).HasColumnType("numeric(12,2)");
            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.Property(e => e.Year);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Brand).WithMany().HasForeignKey(e => e.BrandId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Audience).WithMany().HasForeignKey(e => e.AudienceId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Publisher).WithMany().HasForeignKey(e => e.PublisherId).OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.BrandId);
            entity.HasIndex(e => e.AudienceId);
            entity.HasIndex(e => new { e.BrandId, e.AudienceId, e.Year });
        });
    }

    private static void ConfigureReportInvite(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ReportInvite>(entity =>
        {
            entity.ToTable("report_invite");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RecipientEmail).IsRequired().HasMaxLength(320);
            entity.Property(e => e.Template).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Token).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Client).WithMany().HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Recipient).WithMany().HasForeignKey(e => e.RecipientUserId).OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => e.Token).IsUnique();
            entity.HasIndex(e => new { e.ClientId, e.RecipientUserId, e.Template, e.Year });
        });
    }

    private static void ConfigureInviteEvent(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InviteEvent>(entity =>
        {
            entity.ToTable("invite_event");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Ip).HasMaxLength(64);
            entity.Property(e => e.UserAgent).HasMaxLength(512);

            entity.HasOne(e => e.Invite).WithMany(i => i.Events).HasForeignKey(e => e.InviteId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.InviteId, e.At });
        });
    }

    private static void ConfigurePlacementKpi(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlacementKpi>(entity =>
        {
            entity.ToTable("placement_kpi");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MetricKey).IsRequired().HasMaxLength(50);
            entity.Property(e => e.TargetValue).HasColumnType("numeric(18,4)");
            entity.HasOne(e => e.Placement).WithMany(p => p.Kpis).HasForeignKey(e => e.PlacementId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.PlacementId, e.MetricKey }).IsUnique();
        });
    }

    private static void ConfigurePlacementActual(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlacementActual>(entity =>
        {
            entity.ToTable("placement_actual");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MetricKey).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Value).HasColumnType("numeric(18,4)");
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.HasOne(e => e.Placement).WithMany(p => p.Actuals).HasForeignKey(e => e.PlacementId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.PlacementId, e.Year, e.Month, e.MetricKey }).IsUnique();
        });
    }

    private static void ConfigurePlacementComment(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PlacementComment>(entity =>
        {
            entity.ToTable("placement_comment");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Body).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Placement).WithMany(p => p.Discussion).HasForeignKey(e => e.PlacementId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Author).WithMany().HasForeignKey(e => e.AuthorUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Parent).WithMany(p => p.Replies).HasForeignKey(e => e.ParentId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.PlacementId);
        });
    }

    private static void ConfigureEducationCourse(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EducationCourse>(entity =>
        {
            entity.ToTable("education_course");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.CourseType).HasConversion<int>();
            entity.Property(e => e.Presenter).HasMaxLength(255);
            entity.Property(e => e.CpdInvestmentCost).HasColumnType("numeric(12,2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Brand).WithMany().HasForeignKey(e => e.BrandId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Audience).WithMany().HasForeignKey(e => e.AudienceId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Publisher).WithMany().HasForeignKey(e => e.PublisherId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.BrandId, e.AudienceId });
        });
    }

    private static void ConfigureEducationCourseStatus(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EducationCourseStatus>(entity =>
        {
            entity.ToTable("education_course_status");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.Course).WithMany(c => c.MonthlyStatus).HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.CourseId, e.Year, e.Month }).IsUnique();
        });
    }

    private static void ConfigureEducationPage(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EducationPage>(entity =>
        {
            entity.ToTable("education_page");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Client).WithMany().HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.ClientId, e.Slug }).IsUnique();
        });
    }

    private static void ConfigureEducationChart(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EducationChart>(entity =>
        {
            entity.ToTable("education_chart");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Subtitle).HasMaxLength(500);
            entity.Property(e => e.GroupLabels).HasColumnType("text[]");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Page).WithMany(p => p.Charts).HasForeignKey(e => e.EducationPageId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.EducationPageId);
        });
    }

    private static void ConfigureEducationAnnotation(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EducationAnnotation>(entity =>
        {
            entity.ToTable("education_annotation");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Brand).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Text).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Chart).WithMany(c => c.Annotations).HasForeignKey(e => e.EducationChartId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.CreatedBy).WithMany().HasForeignKey(e => e.CreatedByUserId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => e.EducationChartId);
        });
    }

    private static void ConfigureEducationAsset(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<EducationAsset>(entity =>
        {
            entity.ToTable("education_asset");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.GroupLabel).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Brand).HasMaxLength(100);
            entity.Property(e => e.Type).HasMaxLength(50);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Author).HasMaxLength(255);
            entity.HasOne(e => e.Page).WithMany(p => p.Assets).HasForeignKey(e => e.EducationPageId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.EducationPageId);
        });

        modelBuilder.Entity<EducationAssetValue>(entity =>
        {
            entity.ToTable("education_asset_value");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Value).HasColumnType("numeric(18,4)");
            entity.HasOne(e => e.Asset).WithMany(a => a.Values).HasForeignKey(e => e.EducationAssetId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.EducationAssetId, e.Status, e.Year, e.Month }).IsUnique();
        });
    }

    private static void ConfigureUtmLink(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UtmLink>(entity =>
        {
            entity.ToTable("utm_link");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Destination).IsRequired().HasMaxLength(500);
            entity.Property(e => e.AssetType).HasMaxLength(50);
            entity.Property(e => e.CreativeCode).HasMaxLength(50);
            entity.Property(e => e.OsCode).HasMaxLength(50);
            entity.Property(e => e.Url).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.LiveMonths).HasColumnType("integer[]");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Client).WithMany().HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Placement).WithMany().HasForeignKey(e => e.PlacementId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Course).WithMany().HasForeignKey(e => e.CourseId).OnDelete(DeleteBehavior.SetNull);
            entity.HasIndex(e => e.ClientId);
            entity.HasIndex(e => e.OsCode);
        });
    }

    private static void ConfigureUtmLinkClicks(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UtmLinkClicks>(entity =>
        {
            entity.ToTable("utm_link_clicks");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.UtmLink).WithMany(u => u.MonthlyClicks).HasForeignKey(e => e.UtmLinkId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UtmLinkId, e.Year, e.Month }).IsUnique();
        });
    }

    private static void ConfigureMonthSnapshot(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MonthSnapshot>(entity =>
        {
            entity.ToTable("month_snapshot");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Status).HasConversion<int>();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.Brand).WithMany().HasForeignKey(e => e.BrandId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Audience).WithMany().HasForeignKey(e => e.AudienceId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.BrandId, e.AudienceId, e.Year, e.Month }).IsUnique();
        });
    }

    private static void ConfigureAppUser(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("app_user");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).HasConversion<int>();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Name).HasMaxLength(255);
            entity.Property(e => e.EntraId).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => e.Email).IsUnique();
            entity.HasIndex(e => e.EntraId);
        });
    }

    private static void ConfigureUserClient(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserClient>(entity =>
        {
            entity.ToTable("user_client");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.User).WithMany(u => u.Clients).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Client).WithMany().HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserId, e.ClientId }).IsUnique();
        });
    }

    private static void ConfigureMagicLink(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MagicLink>(entity =>
        {
            entity.ToTable("magic_link");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.TokenHash).IsRequired().HasMaxLength(128);
            entity.Property(e => e.IpAddress).HasMaxLength(45);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => e.TokenHash).IsUnique();
            entity.HasIndex(e => e.Email);
        });
    }

    private static void ConfigureUserRole(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("user_role");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Role).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(e => e.User).WithMany(u => u.Roles).HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.UserId, e.Role }).IsUnique();
        });
    }

    private static void ConfigureAuditLog(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.ToTable("audit_log");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EntityType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.EntityId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Action).IsRequired().HasMaxLength(30);
            entity.Property(e => e.BeforeJson).HasColumnType("jsonb");
            entity.Property(e => e.AfterJson).HasColumnType("jsonb");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => new { e.EntityType, e.EntityId });
            entity.HasIndex(e => e.UserId);
        });
    }

    private static void ConfigureImportRun(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ImportRun>(entity =>
        {
            entity.ToTable("import_run");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(300);
            entity.Property(e => e.ContentHash).IsRequired().HasMaxLength(64);
            entity.Property(e => e.FormatId).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ImportedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => new { e.ClientId, e.ContentHash });
        });
    }

    private static void ConfigureImportNameAlias(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ImportNameAlias>(entity =>
        {
            entity.ToTable("import_name_alias");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SourceName).IsRequired().HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne<Client>().WithMany().HasForeignKey(e => e.ClientId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Placement>().WithMany().HasForeignKey(e => e.PlacementId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => new { e.ClientId, e.SourceName }).IsUnique();
        });
    }

    private static void ConfigureImportAiCache(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ImportAiCache>(entity =>
        {
            entity.ToTable("import_ai_cache");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ContentHash).IsRequired().HasMaxLength(64);
            entity.Property(e => e.SuggestionsJson).IsRequired().HasColumnType("jsonb");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => new { e.ClientId, e.ContentHash }).IsUnique();
        });
    }

    private static void ConfigureImportAiLog(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ImportAiLog>(entity =>
        {
            entity.ToTable("import_ai_log");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(300);
            entity.Property(e => e.ContentHash).IsRequired().HasMaxLength(64);
            entity.Property(e => e.Model).IsRequired().HasMaxLength(100);
            entity.Property(e => e.SystemPrompt).IsRequired();
            entity.Property(e => e.TranscriptJson).IsRequired().HasColumnType("jsonb");
            entity.Property(e => e.AnswerJson).HasColumnType("jsonb");
            entity.Property(e => e.VerificationJson).IsRequired().HasColumnType("jsonb");
            entity.Property(e => e.CellsReadJson).IsRequired().HasColumnType("jsonb");
            entity.Property(e => e.GroundingJson).IsRequired().HasColumnType("jsonb");
            entity.Property(e => e.OutcomeJson).HasColumnType("jsonb");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasIndex(e => new { e.ClientId, e.ContentHash });
        });
    }
}
