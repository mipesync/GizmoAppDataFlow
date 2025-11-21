using System.Text.Json.Serialization;

namespace GizmoAppDataFlow.Models;

public class AppLinkExportModel
{
    [JsonIgnore]
    public int? ApplicationId { get; set; }
    public string Caption { get; set; } = null!;
    public string? Description { get; set; }
    public string Url { get; set; } = null!;
    public int? DisplayOrder { get; set; }
    public Guid Guid { get; set; }
}