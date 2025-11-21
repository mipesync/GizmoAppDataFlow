namespace GizmoAppDataFlow.Models;

public class AppExeLicenseExportModel
{
    public string Name { get; set; } = null!;
    public Guid Guid { get; set; }
    public string Plugin { get; set; } = null!;
    public string Assembly { get; set; } = null!;
    public byte[]? Settings { get; set; }
}