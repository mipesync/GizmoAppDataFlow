namespace GizmoAppDataFlow.Models;

public class PersonalFileDirectoryOptions
{
    public string ExcludeFiles { get; set; } = string.Empty;
    public string ExcludeDirectories { get; set; } = string.Empty;
    public string IncludeFiles { get; set; } = string.Empty;
    public string IncludeDirectories { get; set; } = string.Empty;
}