using GizmoAppDataFlow.Dtos;
using GizmoAppDataFlow.Service;
using Microsoft.AspNetCore.Mvc;

namespace GizmoAppDataFlow.Controllers;

/// <summary>
/// Export controller
/// </summary>
[Route("api/export")]
[Produces("application/json")]
[ApiController]
public class ExportController : Controller
{
    private readonly ExportService _exportService;

    public ExportController(ExportService exportService)
    {
        _exportService = exportService;
    }

    /// <summary>
    /// Export applications to a zip archive
    /// </summary>
    /// <param name="exportRequestDto"></param> 
    /// <remarks>
    /// About the "ExportAllApps" property:
    /// <ul>
    ///     <li>If true, all available applications are exported. The conditions will not be taken into account in this case</li>
    ///     <li>If false, the applications are exported based on the specified conditions</li>
    /// </ul>
    /// </remarks>
    [HttpPost]
    public async Task<IActionResult> ExportAppsAsync([FromBody] ExportRequestDto exportRequestDto)
    {
        var result = await _exportService.ExportAppsAsync(exportRequestDto);
        return File(result.FileStream, "application/zip", result.FileName);
    }
}