namespace GizmoAppDataFlow.Models;

public class AppExeCdImageExportModel
{
    public string? Path { get; set; }
    public string? MountOptions { get; set; }
    public string? DeviceId { get; set; }
    public bool CheckExitCode { get; set; }
    public Guid Guid { get; set; }
}