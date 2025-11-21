using System.IO.Compression;
using System.Text.Json;
using GizmoAppDataFlow.Models;

namespace GizmoAppDataFlow.Helpers;

public static class ZipArchiveHelper
{
    private const string RootImagePath = "images";
    private const string AppsImagePath = $"{RootImagePath}/apps/";
    private const string ExesImagePath = $"{RootImagePath}/exes/";
    private const string ExportFileName = "exported-data.json";
    
    public static async Task CreateZipArchiveAsync(MemoryStream memoryStream, List<AppExportModel> appExportModels,
        CancellationToken cancellationToken = default)
    {
        using var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Create, leaveOpen: true);
        
        zipArchive.CreateEntry(AppsImagePath);
        zipArchive.CreateEntry(ExesImagePath);

        foreach (var appExportModel in appExportModels)
        {
            await AddAppImagesToArchiveAsync(zipArchive, appExportModel, cancellationToken);
        }

        await AddJsonEntryToArchiveAsync(zipArchive, appExportModels);
    }

    private static async Task AddAppImagesToArchiveAsync(ZipArchive zipArchive, AppExportModel appExportModel,
        CancellationToken cancellationToken = default)
    {
        if (appExportModel.ImageBytes != null)
        {
            appExportModel.ImagePath = await AddImageToArchiveAsync(zipArchive, appExportModel.ImageBytes, AppsImagePath, cancellationToken);
        }

        if (appExportModel.Exes != null)
        {
            foreach (var exe in appExportModel.Exes)
            {
                if (exe.ImageBytes != null)
                {
                    exe.ImagePath = await AddImageToArchiveAsync(zipArchive, exe.ImageBytes, ExesImagePath, cancellationToken);
                }
            }
        }
    }

    private static async Task<string> AddImageToArchiveAsync(ZipArchive zipArchive, byte[] imageBytes, string folderPath,
        CancellationToken cancellationToken = default)
    {
        var fileName = $"{Guid.NewGuid()}.png";
        var filePath = Path.Combine(folderPath, fileName);
        var imageEntry = zipArchive.CreateEntry(filePath);
        
        await using var imageStream = imageEntry.Open();
        await imageStream.WriteAsync(imageBytes, cancellationToken);
        
        return filePath;
    }

    private static async Task AddJsonEntryToArchiveAsync(ZipArchive zipArchive, IEnumerable<AppExportModel> appExportModels)
    {
        var jsonEntry = zipArchive.CreateEntry(ExportFileName);
        await using var jsonStream = jsonEntry.Open();
        await using var writer = new StreamWriter(jsonStream);
        
        var json = JsonSerializer.Serialize(appExportModels);
        await writer.WriteAsync(json);
    }

    public static async Task<List<AppExportModel>?> GetAppsFromArchiveAsync<T>(MemoryStream memoryStream, ILogger<T> logger,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Starting to read ZIP archive");

        using var zipArchive = new ZipArchive(memoryStream, ZipArchiveMode.Read, leaveOpen: true);

        var jsonEntry = zipArchive.GetEntry(ExportFileName);
        if (jsonEntry is null)
        {
            logger.LogError("No data for import was found in the ZIP archive");
            throw new ArgumentNullException(nameof(jsonEntry), "No data for import was found");
        }

        await using var jsonStream = jsonEntry.Open();
        var appList = await JsonSerializer.DeserializeAsync<List<AppExportModel>>(jsonStream, cancellationToken: cancellationToken);
        if (appList?.Count > 0)
        {
            logger.LogInformation($"Deserialized {appList.Count} apps from the JSON file");

            foreach (var appExportModel in appList)
            {
                await LoadImageBytesAsync(zipArchive, appExportModel, logger, cancellationToken);
                await LoadExeImageBytesAsync(zipArchive, appExportModel.Exes, logger, cancellationToken);
            }
        }
        else
        {
            logger.LogWarning("No apps found in the JSON file");
        }

        return appList;
    }

    private static async Task LoadImageBytesAsync<T>(ZipArchive zipArchive, AppExportModel appExportModel, ILogger<T> logger,
        CancellationToken cancellationToken = default)
    {
        if (appExportModel.ImagePath is not null)
        {
            var appImageEntry = zipArchive.GetEntry(appExportModel.ImagePath);
            if (appImageEntry is not null)
            {
                logger.LogInformation($"Loading image bytes for app: {appExportModel.Guid}");
                appExportModel.ImageBytes = await ReadBytesFromZipEntryAsync(appImageEntry, cancellationToken);
            }
            else
            {
                logger.LogWarning($"Image path '{appExportModel.ImagePath}' not found in the ZIP archive");
            }
        }
    }

    private static async Task LoadExeImageBytesAsync<T>(ZipArchive zipArchive, IEnumerable<AppExeExportModel>? exes, ILogger<T> logger,
        CancellationToken cancellationToken = default)
    {
        if (exes?.Any() == true)
        {
            foreach (var appExeExportModel in exes)
            {
                if (appExeExportModel.ImagePath is not null)
                {
                    var exeImageEntry = zipArchive.GetEntry(appExeExportModel.ImagePath);
                    if (exeImageEntry is not null)
                    {
                        logger.LogInformation($"Loading exe image bytes: {appExeExportModel.Guid}");
                        appExeExportModel.ImageBytes = await ReadBytesFromZipEntryAsync(exeImageEntry, cancellationToken);
                    }
                    else
                    {
                        logger.LogWarning($"Exe image path '{appExeExportModel.ImagePath}' not found in the ZIP archive");
                    }
                }
            }
        }
    }

    private static async Task<byte[]> ReadBytesFromZipEntryAsync(ZipArchiveEntry entry,
        CancellationToken cancellationToken = default)
    {
        await using var stream = entry.Open();
        using var memoryStream = new MemoryStream();
        await stream.CopyToAsync(memoryStream, cancellationToken);
        return memoryStream.ToArray();
    }
}