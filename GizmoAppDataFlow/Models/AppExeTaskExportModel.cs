using System.Text.Json.Serialization;
using SharedLib;
using TaskType = GizmoAppDataFlow.Models.Enums.TaskType;

namespace GizmoAppDataFlow.Models;

public class AppExeTaskExportModel
{
    public string Name { get; set; } = null!;
    public Guid Guid { get; set; }
    public TaskType TaskType { get; set; }
    
    public ExecutableTaskActivationType Activation { get; set; }
    public int UseOrder { get; set; }
    public bool IsEnabled { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public AppExeTaskJunctionExportModel? TaskJunction { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public AppExeTaskNotificationExportModel? TaskNotification { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public AppExeTaskScriptExportModel? TaskScript { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public AppExeTaskProcessExportModel? TaskProcess { get; set; }
}