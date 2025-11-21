using SharedLib;

namespace GizmoAppDataFlow.Models;

public class AppExeTaskNotificationExportModel
{
    public string? Title { get; set; }
    public string? Message { get; set; }
    public TaskNotificationOptionType? NotificationOptions { get; set; }
}