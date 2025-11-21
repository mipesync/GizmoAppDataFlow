using SharedLib;

namespace GizmoAppDataFlow.Models;

public class AppExeTaskScriptExportModel
{
    public ScriptTypes? ScriptType { get; set; }
    public string Data { get; set; } = null!;
    public TaskProcessOptionType ProcessOptions { get; set; }
}