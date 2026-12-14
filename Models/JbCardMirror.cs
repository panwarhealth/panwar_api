namespace Panwar.Api.Models;

public class JbCardMirror
{
    public Guid CardId { get; set; }
    public Guid ListId { get; set; }
    public int SortOrder { get; set; }

    public JbCard Card { get; set; } = null!;
    public JbList List { get; set; } = null!;
}
