using System.Text.Json.Serialization;

namespace GizmoAppDataFlow.Models;

public class AppGroupExportModel
{
    [JsonIgnore]
    public int? ApplicationId { get; set; }
    public string Name { get; set; } = null!;
    public Guid Guid { get; set; }
}