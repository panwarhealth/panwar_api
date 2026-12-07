using Panwar.Api.Models.Enums;

namespace Panwar.Api.Models;

public class TsReportSchedule
{
    public Guid Id { get; set; }
    public Guid PersonId { get; set; }
    public required string Name { get; set; }
    public List<Guid> ClientIds { get; set; } = [];
    public List<Guid> JobIds { get; set; } = [];
    public List<Guid> TaskIds { get; set; } = [];
    public List<Guid> PersonIds { get; set; } = [];
    public List<string> Roles { get; set; } = [];
    public bool OpenOnly { get; set; }
    public TsReportFrequency Frequency { get; set; }
    public TsReportFormat Format { get; set; }
    public DateTime NextSendAt { get; set; }
    public DateTime? LastSentAt { get; set; }
    public DateTime CreatedAt { get; set; }

    public TsPerson Person { get; set; } = null!;
}
