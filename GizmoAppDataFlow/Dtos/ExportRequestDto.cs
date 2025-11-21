using GizmoAppDataFlow.Models.Enums;

namespace GizmoAppDataFlow.Dtos;

public class ExportRequestDto
{
    /// <summary>
    /// App export conditions
    /// </summary>
    public ExportConditions? Conditions { get; set; }
    /// <summary>
    /// Export flag
    /// </summary>
    public bool ExportAllApps { get; set; } = false;

    /// <summary>
    /// Type of export source
    /// </summary>
    /// <remarks>
    /// The default value is export from the database
    /// </remarks>
    public SourceType ExportSourceType { get; set; } = SourceType.ClientDataBase;
}