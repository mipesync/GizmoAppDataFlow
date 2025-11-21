using System.Text.Json;
using GizmoAppDataFlow.Dtos;
using GizmoAppDataFlow.Service;
using Microsoft.AspNetCore.Mvc;

namespace GizmoAppDataFlow.Controllers;

/// <summary>
/// Import controller
/// </summary>
[Route("api/import")]
[Produces("application/json")]
[ApiController]
public class ImportController : ControllerBase
{
    private readonly ImportService _importService;

    public ImportController(ImportService importService)
    {
        _importService = importService;
    }

    /// <summary>
    /// Check for conflicts before importing applications from a zip archive
    /// </summary>
    /// <param name="importRequestDto"></param>
    [HttpPost("check-conflicts")]
    public async Task<IActionResult> CheckForConflictsAsync([FromForm] ImportFileRequestDto importRequestDto)
    {
        var conflictsResponse = await _importService.CheckForConflictsAsync(importRequestDto);
        return Ok(conflictsResponse);
    }

    /// <summary>
    /// Import applications from a zip archive
    /// </summary>
    /// <param name="importRequestDto"></param>
    [HttpPost]
    public async Task<IActionResult> ImportAppsAsync([FromBody] ImportRequestDto importRequestDto)
    {
        var importResponse = await _importService.ImportAppsAsync(importRequestDto);
        return Ok(importResponse);
    }
}