using SharedLib;

namespace GizmoAppDataFlow.Models;

public class AppExePersonalFileExportModel
{
    public string Name { get; set; } = null!;
    public string? Caption { get; set; }
    public string? Description { get; set; }
    public bool Accessible { get; set; }
    public string Source { get; set; } = null!;
    public PersonalFileActivationType? Activation { get; set; }
    public PersonalFileDeactivationType? Deactivation { get; set; }
    public int? MaxQuota { get; set; }
    public int? CompressionLevel { get; set; }
    public Guid Guid { get; set; }
    public PersonalUserFileType? Type { get; set; }
    public PersonalUserFileOptionType? Options { get; set; }
    public PersonalFileDirectoryOptions DirectoryOptions { get; set; } = new();
}