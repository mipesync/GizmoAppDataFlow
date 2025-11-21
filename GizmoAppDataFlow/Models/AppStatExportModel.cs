namespace GizmoAppDataFlow.Models;

public class AppStatExportModel
{
    public double? Span { get; set; }
    public DateTime? StartTime { get; set; }
    public int? AppId { get; set; }
    public int? AppExeId { get; set; }
    public int? HostId { get; set; }
    public int? UserId { get; set; }     
    public int BranchId
    {
        get; set;
    }
}