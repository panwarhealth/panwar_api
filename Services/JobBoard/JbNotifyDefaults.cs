using Panwar.Api.Models.Enums;

namespace Panwar.Api.Services.JobBoard;

public static class JbNotifyDefaults
{
    public static bool Bell(JbNotificationKind kind) => true;

    public static bool Email(JbNotificationKind kind) => kind is JbNotificationKind.Tag or JbNotificationKind.Step;
}
