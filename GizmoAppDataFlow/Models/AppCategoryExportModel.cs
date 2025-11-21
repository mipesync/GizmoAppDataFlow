using System.Text.Json.Serialization;

namespace GizmoAppDataFlow.Models;

public class AppCategoryExportModel
{
    public string Name { get; set; } = null!;
    public Guid Guid { get; set; }
    [JsonIgnore]
    public int? ParentId { get; set; }
    
    public AppCategoryExportModel? Parent { get; set; }
}