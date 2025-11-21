using AutoMapper;
using Gizmo.DAL.Contexts;
using GizmoAppDataFlow.Dtos;
using GizmoAppDataFlow.Extension;
using GizmoAppDataFlow.Helpers;
using GizmoAppDataFlow.Interfaces;
using GizmoAppDataFlow.Models;
using GizmoAppDataFlow.Models.Enums;
using GizmoAppDataFlow.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using File = System.IO.File;

namespace GizmoAppDataFlow.Service;

public class ExportService
{
    private readonly IMapper _mapper;
    private readonly DbService _clientDbService;
    private readonly DbService _serverDbService;
    private readonly ILogger<ExportService> _logger;
    private readonly DefaultOptions _defaultOptions;

    public ExportService(IMapper mapper, ILogger<ExportService> logger, IDbContextFactory dbContextFactory, IOptions<DefaultOptions> defaultOptions)
    {
        _mapper = mapper;
        _logger = logger;
        _defaultOptions = defaultOptions.Value;
        _clientDbService = new DbService(mapper, new Logger<DbService>(new LoggerFactory()), dbContextFactory.Create("ClientConnection"));
        _serverDbService = new DbService(mapper, new Logger<DbService>(new LoggerFactory()), dbContextFactory.Create("ServerConnection"));
    }
    
    public async Task<ExportResultModel> ExportAppsAsync(ExportRequestDto exportRequestDto, CancellationToken cancellationToken = default)
    {
        try
        {
            if (exportRequestDto.Conditions is null && !exportRequestDto.ExportAllApps)
                throw new ArgumentException("Specify export conditions or enable export of all data");

            var appList = await GetAppListAsync(exportRequestDto.Conditions, exportRequestDto.ExportAllApps, 
                exportRequestDto.ExportSourceType, cancellationToken);
            
            var appExportModels = appList.Select(app => _mapper.Map<AppExportModel>(app)).ToList();

            using var memoryStream = new MemoryStream();
            await ZipArchiveHelper.CreateZipArchiveAsync(memoryStream, appExportModels, cancellationToken);

            memoryStream.Seek(0, SeekOrigin.Begin);
            var archiveName = $"gizmo_export-{DateTime.UtcNow:yyyy-MM-dd_HH-mm}.zip";
            
            if (_defaultOptions.SaveLocalFile)
                await SaveToFileAsync(memoryStream, archiveName, cancellationToken);

            memoryStream.Seek(0, SeekOrigin.Begin);
            var memoryStreamCopy = new MemoryStream();
            await memoryStream.CopyToAsync(memoryStreamCopy, cancellationToken);
            memoryStreamCopy.Seek(0, SeekOrigin.Begin);

            return new ExportResultModel(memoryStreamCopy, archiveName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during export process");
            throw;
        }
    }
    
    private async Task<List<AppExportModel>> GetAppListAsync(ExportConditions? exportConditions, bool exportAllData, 
        SourceType exportSourceType, CancellationToken cancellationToken = default)
    {
        var data = exportSourceType switch
        {
            SourceType.ClientDataBase => exportAllData
                ? await _clientDbService.GetAllAppsFromDbAsync(cancellationToken)
                : await _clientDbService.GetAppsByConditionsFromDbAsync(exportConditions!, cancellationToken),
            SourceType.ServerDatabase => exportAllData
                ? await _serverDbService.GetAllAppsFromDbAsync(cancellationToken)
                : await _serverDbService.GetAppsByConditionsFromDbAsync(exportConditions!, cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(exportSourceType), exportSourceType, null)
        };
        return data;
    }

    private static async Task SaveToFileAsync(Stream memoryStream, string archiveName, CancellationToken cancellationToken = default)
    {
        var filePathZip = Path.Combine(Directory.GetCurrentDirectory(), archiveName);
        await using var fileStream = File.Create(filePathZip);
        await memoryStream.CopyToAsync(fileStream, cancellationToken);
    }
}