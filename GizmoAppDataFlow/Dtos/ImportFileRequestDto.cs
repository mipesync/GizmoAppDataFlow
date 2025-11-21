using GizmoAppDataFlow.Models.Enums;

namespace GizmoAppDataFlow.Dtos;

public class ImportFileRequestDto //TODO: Валидация входного файла
{
    public IFormFile File { get; set; }
    /// <summary>
    /// Type of export source
    /// </summary>
    /// <remarks>
    /// The default value is export from the database
    /// </remarks>
    public SourceType ExportSourceType { get; set; } = SourceType.ClientDataBase;
}