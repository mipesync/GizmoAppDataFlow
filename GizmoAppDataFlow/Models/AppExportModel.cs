using System.Text.Json.Serialization;
using SharedLib;

namespace GizmoAppDataFlow.Models;

public class AppExportModel
{
    public string Title { get; set; } = null!;
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public DateTime? ReleaseDate { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Version { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public AppOptionType? Options { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? AgeRating { get; set; }
    public Guid Guid { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? DefaultExecutableId { get; set; }
    
    [JsonIgnore]
    public byte[]? ImageBytes { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? ImagePath { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public IEnumerable<AppExeExportModel>? Exes { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public AppEnterpriseExportModel? Publisher { get; set; }
    
    [JsonIgnore]
    public int? PublisherId { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public AppEnterpriseExportModel? Developer { get; set; }
    
    [JsonIgnore]
    public int? DeveloperId { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public AppCategoryExportModel? Category { get; set; }
    
    [JsonIgnore]
    public int? ApplicationCategoryId { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public IEnumerable<AppLinkExportModel>? Links { get; set; }
    
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public IEnumerable<AppGroupExportModel>? Groups { get; set; }
}