using SharedLib;

namespace GizmoAppDataFlow.Models;

public class AppExeTaskJunctionExportModel
{
    public string SourceDirectory { get; set; } = null!;
    public string DestinationDirectory { get; set; } = null!;
    public TaskJunctionOptionType? Options { get; set; }
}