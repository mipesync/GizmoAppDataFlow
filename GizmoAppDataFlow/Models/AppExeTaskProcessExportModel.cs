using SharedLib;

namespace GizmoAppDataFlow.Models;

public class AppExeTaskProcessExportModel
{
    public string FileName { get; set; } = null!;
    public string? Arguments { get; set; }
    public string? WorkingDirectory { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public TaskProcessOptionType ProcessOptions { get; set; }
}