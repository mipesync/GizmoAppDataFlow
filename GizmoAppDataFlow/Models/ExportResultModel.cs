namespace GizmoAppDataFlow.Models;

public class ExportResultModel
{
    public MemoryStream FileStream { get; init; }
    public string FileName { get; init; }

    public ExportResultModel(MemoryStream fileStream, string fileName)
    {
        FileStream = fileStream;
        FileName = fileName;
    }
}