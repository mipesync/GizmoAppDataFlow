using CyClone;
using SharedLib;

namespace GizmoAppDataFlow.Models;

public class AppExeDeploymentExportModel
{
    public string Name { get; set; } = null!;
    public string? RegistryString { get; set; }
    public string Source { get; set; } = null!;
    public string Destination { get; set; } = null!;
    public Guid Guid { get; set; }
    public FileInfoLevel? ComparisonLevel { get; set; }
    public DeployOptionType Options { get; set; }
}