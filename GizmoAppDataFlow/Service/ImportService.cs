using System.Collections;
using AutoMapper;
using Gizmo.DAL.Contexts;
using Gizmo.DAL.Entities;
using GizmoAppDataFlow.Dtos;
using GizmoAppDataFlow.Helpers;
using GizmoAppDataFlow.Interfaces;
using GizmoAppDataFlow.Models;
using GizmoAppDataFlow.Models.Enums;
using GizmoAppDataFlow.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using static GizmoAppDataFlow.Helpers.ReflectionHelper;

namespace GizmoAppDataFlow.Service;

public class ImportService
{
    private readonly ILogger<ImportService> _logger;
    private readonly IMemoryCache _cache;
    private readonly DbService _clientDbService;
    private readonly DbService _serverDbService;
    private readonly DefaultDbContext _clientDbContext;
    private readonly DefaultDbContext _serverDbContext;
    private readonly DefaultOptions _defaultOptions;

    public ImportService(ILogger<ImportService> logger, IMemoryCache cache, IMapper mapper,
        IDbContextFactory dbContextFactory, IOptions<DefaultOptions> defaultOptions)
    {
        _logger = logger;
        _cache = cache;
        _defaultOptions = defaultOptions.Value;
        _clientDbContext = dbContextFactory.Create("ClientConnection");
        _serverDbContext = dbContextFactory.Create("ServerConnection");
        _clientDbService = new DbService(mapper, new Logger<DbService>(new LoggerFactory()), _clientDbContext);
        _serverDbService = new DbService(mapper, new Logger<DbService>(new LoggerFactory()), _serverDbContext);
        
        InitializeLogger(_logger);
    }

    public async Task<ImportConflictsResponseDto> CheckForConflictsAsync(ImportFileRequestDto importRequestDto, 
        CancellationToken cancellationToken = default)
    {
        using var memoryStream = new MemoryStream();
        await importRequestDto.File.CopyToAsync(memoryStream, cancellationToken);
        var appList = await ZipArchiveHelper.GetAppsFromArchiveAsync(memoryStream, _logger, cancellationToken);
        
        var dbContext = importRequestDto.ExportSourceType switch
        {
            SourceType.ClientDataBase => _clientDbContext,
            SourceType.ServerDatabase => _serverDbContext
        };

        if (appList is null || appList.Count <= 0)
        {
            throw new ArgumentNullException(nameof(appList), "No data for import was found");
        }

        var importDto = new ImportConflictsResponseDto();

        foreach (var app in appList)
        {
            await CheckAppConflictsAsync(app, importDto, dbContext, cancellationToken);

            if (app.Exes?.Count() > 0)
            {
                foreach (var exe in app.Exes)
                {
                    await CheckExeConflictsAsync(exe, importDto, dbContext, cancellationToken);
                }
            }

            if (app.Groups?.Count() > 0)
            {
                await CheckConflictAsync(app.Groups, EntityType.Group, dbContext.AppGroups, importDto, 
                    nameof(AppGroupExportModel.Name), cancellationToken);
            }

            if (app.Publisher is not null)
            {
                await CheckConflictAsync([app.Publisher], EntityType.Publisher, dbContext.Enterprises, importDto, 
                    nameof(AppEnterpriseExportModel.Name), cancellationToken);
            }
            
            if (app.Developer is not null)
            {
                await CheckConflictAsync([app.Developer], EntityType.Developer, dbContext.Enterprises, importDto, 
                    nameof(AppEnterpriseExportModel.Name), cancellationToken);
            }
        }

        var cachedDataId = Guid.NewGuid();
        _cache.Set(cachedDataId, new KeyValuePair<SourceType, List<AppExportModel>?>(importRequestDto.ExportSourceType, appList), 
            new MemoryCacheEntryOptions().SetAbsoluteExpiration(TimeSpan.FromMinutes(_defaultOptions.CacheExpiration)));
        
        importDto.UpdateConflictsStatus();
        importDto.CachedDataId = cachedDataId;
        return importDto;
    }

    private async Task CheckAppConflictsAsync(AppExportModel app, ImportConflictsResponseDto importDto, 
        DefaultDbContext dbContext, CancellationToken cancellationToken = default)
    {
        await CheckConflictAsync([app], EntityType.App, dbContext.Applications, importDto, nameof(AppExportModel.Title), 
            cancellationToken);

        if (app.Category is not null)
        {
            await CheckConflictAsync([app.Category], EntityType.Category, dbContext.Categories, importDto, 
                nameof(AppCategoryExportModel.Name), cancellationToken);
        }

        if (app.Links?.Count() > 0)
        {
            await CheckConflictAsync(app.Links, EntityType.Link, dbContext.AppLinks, importDto, 
                nameof(AppLinkExportModel.Caption), cancellationToken);
        }
    }

    private async Task CheckExeConflictsAsync(AppExeExportModel exe, ImportConflictsResponseDto importDto, 
        DefaultDbContext dbContext, CancellationToken cancellationToken = default)
    {
        await CheckConflictAsync([exe], EntityType.Exe, dbContext.AppExes, importDto, nameof(AppExeExportModel.Caption), 
            cancellationToken);

        if (exe.Licenses?.Count > 0)
        {
            await CheckConflictAsync(exe.Licenses, EntityType.License, dbContext.Licenses, importDto, 
                nameof(AppExeLicenseExportModel.Name), cancellationToken);
        }

        if (exe.PersonalFiles?.Count > 0)
        {
            await CheckConflictAsync(exe.PersonalFiles, EntityType.PersonalFile, dbContext.PersonalFiles, importDto, 
                nameof(AppExePersonalFileExportModel.Name), cancellationToken);
        }

        if (exe.CdImages?.Count > 0)
        {
            await CheckConflictAsync(exe.CdImages, EntityType.CdImage, dbContext.AppExeCdImages, importDto, null, cancellationToken);
        }

        if (exe.Deployments?.Count > 0)
        {
            await CheckConflictAsync(exe.Deployments, EntityType.Deployment, dbContext.Deployments, importDto, 
                nameof(AppExeDeploymentExportModel.Name), cancellationToken);
        }

        if (exe.Tasks?.Count > 0)
        {
            await CheckConflictAsync(exe.Tasks, EntityType.Task, dbContext.Tasks, importDto, 
                nameof(AppExeTaskExportModel.Name), cancellationToken);
        }
    }
    
    private async Task CheckConflictAsync<TEntity, TContext>(IEnumerable<TEntity> entities, EntityType importEntityType, 
        IQueryable<TContext> dbSet, ImportConflictsResponseDto importDto, string? entityNameProperty = null, 
        CancellationToken cancellationToken = default) 
        where TEntity : class
        where TContext : class
    {
        foreach (var entity in entities)
        {
            string? entityName; 
            var entityGuid = GetPropertyValue<Guid>(entity, "Guid");
            
            var existByGuid = await dbSet.AsNoTracking().FirstOrDefaultAsync(e => 
                EF.Property<Guid>(e, "Guid") == entityGuid, cancellationToken);

            if (existByGuid is not null)
            {
                entityName = GetPropertyValue<string>(entity, entityNameProperty);
                AddToConflictList(importEntityType, ConflictReason.Guid, 
                    GetPropertyValue<int>(existByGuid, "Id"), entityName, entityGuid, importDto);
                continue;
            }
            
            if (entityNameProperty is not null)
            {
                entityName = GetPropertyValue<string>(entity, entityNameProperty);
                var existByName = await dbSet.AsNoTracking().FirstOrDefaultAsync(e =>
                    EF.Property<string>(e, entityNameProperty) == entityName, 
                    cancellationToken);

                if (existByName is not null)
                {
                    AddToConflictList(importEntityType, ConflictReason.Name, 
                        GetPropertyValue<int>(existByName, "Id"), entityName, entityGuid, importDto);
                }
            }
        }
    }

    private async Task<TEntity> GetEntityByGuidAsync<TEntity>(IQueryable<TEntity> dbSet, Guid guid, 
        CancellationToken cancellationToken = default)
    {
        return await dbSet.FirstOrDefaultAsync(e => 
            EF.Property<Guid>(e, "Guid") == guid, cancellationToken);
    }
    
    private void AddToConflictList(EntityType importEntityType, ConflictReason reason, int id, string? name, Guid? guid, 
        ImportConflictsResponseDto importDto)
    {
        if (!importDto.Conflicts.ContainsKey(importEntityType))
        {
            importDto.Conflicts[importEntityType] = new List<ConflictModel>();
        }

        importDto.Conflicts[importEntityType]!.Add(new ConflictModel
        {
            ConflictReason = reason,
            Item = new ConflictModel.ConflictItem { Id = id, Name = name, Guid = guid }
        });
    }

    public async Task<ImportReportResponseDto> ImportAppsAsync(ImportRequestDto importDto, CancellationToken cancellationToken = default)
    {
        if (!_cache.TryGetValue(importDto.CachedDataId, out KeyValuePair<SourceType, List<AppExportModel>?>? cachedItems) || cachedItems?.Value is null)
            throw new KeyNotFoundException($"Cached data with the key '{importDto.CachedDataId}' not found");
        
        var dbContext = cachedItems.Value.Key switch
        {
            SourceType.ClientDataBase => _clientDbContext,
            SourceType.ServerDatabase => _serverDbContext
        };
        
        var importReport = new ImportReportResponseDto();
            
        foreach (var app in cachedItems.Value.Value)
        {
            if (app.Category is not null)
            {
                app.ApplicationCategoryId = (await ImportParentCategoriesAsync(importReport, EntityType.Category,
                    cachedItems.Value.Key, app.Category.Name, app.Category.Guid, nameof(app.Category.Name),
                    importDto.Conflicts, dbContext.Categories, app.Category, cancellationToken)).Id;
            }

            if (app.Developer is not null)
            {
                app.DeveloperId = (await ResolveConflictAsync(importReport, EntityType.Developer, cachedItems.Value.Key,
                    app.Developer.Name, app.Developer.Guid, nameof(app.Developer.Name),
                    importDto.Conflicts, dbContext.Enterprises, app.Developer, cancellationToken)).Id;
            }
            
            if (app.Publisher is not null)
            {
                app.PublisherId = (await ResolveConflictAsync(importReport, EntityType.Publisher, cachedItems.Value.Key,
                    app.Publisher.Name, app.Publisher.Guid, nameof(app.Publisher.Name),
                    importDto.Conflicts, dbContext.Enterprises, app.Publisher, cancellationToken)).Id;
            }
            
            var appResolveResult = await ResolveConflictAsync<App>(importReport, EntityType.App, 
                cachedItems.Value.Key, app.Title, app.Guid, nameof(app.Title), importDto.Conflicts, 
                dbContext.Applications, app, cancellationToken);
            
            if (app.Exes?.Count() > 0)
            {
                foreach (var exe in app.Exes)
                {
                    exe.ApplicationId = appResolveResult.Id;
                    
                    var exeResolveResult = await ResolveConflictAsync<AppExe>(importReport, EntityType.Exe, 
                        cachedItems.Value.Key, exe.Caption, exe.Guid, nameof(exe.Caption), 
                        importDto.Conflicts, dbContext.AppExes, exe, cancellationToken);
                    
                    await ImportEntitiesAsync(importReport, EntityType.License, cachedItems.Value.Key, 
                        nameof(AppExeLicenseExportModel.Name), exe.Licenses, dbContext.Licenses, importDto, cancellationToken);
                    
                    await ImportEntitiesAsync(importReport, EntityType.PersonalFile, cachedItems.Value.Key, 
                        nameof(AppExePersonalFileExportModel.Name), exe.PersonalFiles, dbContext.PersonalFiles, 
                        importDto, cancellationToken, exeResolveResult);
                    
                    await ImportEntitiesAsync(importReport, EntityType.Deployment, cachedItems.Value.Key, 
                        nameof(AppExeDeploymentExportModel.Name), exe.Deployments, dbContext.Deployments, 
                        importDto, cancellationToken, exeResolveResult);

                    if (exe.Tasks?.Count > 0)
                    {
                        foreach (var task in exe.Tasks)
                        {
                            dynamic taskDbSet; 
                            switch (task.TaskType)
                            {
                                case TaskType.Process:
                                    taskDbSet = dbContext.TasksProcess;
                                    break;
                                case TaskType.Script:
                                    taskDbSet = dbContext.TasksScript;
                                    break;
                                case TaskType.Junction:
                                    taskDbSet = dbContext.TasksJunction;
                                    break;
                                case TaskType.Notification:
                                    taskDbSet = dbContext.TasksNotification;
                                    break;
                                default:
                                    throw new ArgumentOutOfRangeException();
                            }
                            await ResolveConflictAsync(importReport, EntityType.Task, cachedItems.Value.Key,
                                GetPropertyValue<string>(task, nameof(AppExeTaskExportModel.Name)),
                                GetPropertyValue<Guid>(task, "Guid"),
                                nameof(AppExeTaskExportModel.Name), importDto.Conflicts, 
                                taskDbSet, task, cancellationToken, exeResolveResult);
                        }
                    }
                }
            }
            
            if (app.Links is not null)
            {
                foreach (var link in app.Links)
                {
                    link.ApplicationId = appResolveResult.Id;
                    await ResolveConflictAsync(importReport, EntityType.Link, cachedItems.Value.Key,
                        link.Caption, link.Guid, nameof(link.Caption), 
                        importDto.Conflicts, dbContext.AppLinks,  link, cancellationToken, appResolveResult);
                }
            }

            if (app.Groups is not null)
            {
                foreach (var group in app.Groups)
                {
                    group.ApplicationId = appResolveResult.Id;
                    await ResolveConflictAsync(importReport, EntityType.Group, cachedItems.Value.Key,
                        group.Name, group.Guid, nameof(group.Name), 
                        importDto.Conflicts, dbContext.AppGroups,  group, cancellationToken, appResolveResult);
                }
            }
        }
        
        _cache.Remove(importDto.CachedDataId);
        return importReport;
    }
    
    private async Task<List<TEntity>> ImportEntitiesAsync<TImport, TEntity>(ImportReportResponseDto importReport,
        EntityType entityType, SourceType importSourceType, string? entityNameProperty, IEnumerable<TImport>? items, DbSet<TEntity> dbSet,
        ImportRequestDto importDto, CancellationToken cancellationToken, object? parent = null)
        where TEntity : class
        where TImport : class
    {
        if (items == null) return [];

        var resultList = new List<TEntity>();
        foreach (var item in items)
        {
            var result = await ResolveConflictAsync(importReport, entityType, importSourceType,
                GetPropertyValue<string>(item, entityNameProperty),
                GetPropertyValue<Guid>(item, "Guid"),
                entityNameProperty, importDto.Conflicts, dbSet, item, cancellationToken, parent);
            resultList.Add(result);
        }
        return resultList;
    }
    
    private async Task<TEntity> ResolveConflictAsync<TEntity>(ImportReportResponseDto importReport,
        EntityType importEntityType, SourceType importSourceType, string? entityName, Guid entityGuid, string? entityNameProperty, 
        Dictionary<EntityType, List<ConflictResolveModel>>? conflicts, DbSet<TEntity> dbSet, object importEntity, 
        CancellationToken cancellationToken = default, object? parent = null, params object[] parameters) 
        where TEntity: class
    {
        if (importEntityType != EntityType.CdImage && string.IsNullOrEmpty(entityNameProperty))
            throw new ArgumentException($"The variable containing the name of the name property must be specified for entity '{typeof(TEntity).Name}'");

        var resultEntity = Activator.CreateInstance<TEntity>();
        
        ConflictAction conflictAction;
        if (conflicts is not null && conflicts.TryGetValue(importEntityType, out var conflictResolveModels) &&
            conflictResolveModels.Count > 0 && conflictResolveModels.FirstOrDefault(cr =>
                cr.Item.Name == entityName || cr.Item.Guid == entityGuid) is { } conflictResolveModel &&
            conflictResolveModel.ConflictAction != ConflictAction.None)
        {
            var existEntity = await GetExistingEntityAsync(importSourceType, conflictResolveModel.Item.Id, 
                dbSet, cancellationToken);
            if (existEntity is null)
            {
                conflictAction = ConflictAction.ImportAsNew;
                switch (importSourceType)
                {
                    case SourceType.ClientDataBase:
                        resultEntity = await _clientDbService.ImportNewAsync<TEntity, object>(importEntity, parent, cancellationToken);
                        break;
                    case SourceType.ServerDatabase:
                        resultEntity = await _serverDbService.ImportNewAsync<TEntity, object>(importEntity, parent, cancellationToken);
                        break;
                }
            }
            else
            {
                conflictAction = conflictResolveModel.ConflictAction;
                if (conflictAction == ConflictAction.Replace)
                {
                    switch (importSourceType)
                    {
                        case SourceType.ClientDataBase:
                            resultEntity = await _clientDbService.ReplaceEntityAsync(existEntity, importEntity, entityNameProperty, 
                                parent, cancellationToken);
                            break;
                        case SourceType.ServerDatabase:
                            resultEntity = await _serverDbService.ReplaceEntityAsync(existEntity, importEntity, entityNameProperty, 
                                parent, cancellationToken);
                            break;
                    }
                }
                if (conflictAction == ConflictAction.Update)
                {
                    switch (importEntityType)
                    {
                        case EntityType.App:
                            switch (importSourceType)
                            {
                                case SourceType.ClientDataBase:
                                    resultEntity = await _clientDbService.UpdateEntityAsync(existEntity, cancellationToken, parameters);
                                    break;
                                case SourceType.ServerDatabase:
                                    resultEntity = await _serverDbService.UpdateEntityAsync(existEntity, cancellationToken, parameters);
                                    break;
                            }
                            break;
                        default:
                            throw new ArgumentException($"Unsupported action for an entity of type '{typeof(TEntity).Name}'");
                    }
                }
                if (conflictAction == ConflictAction.ImportAsNew)
                {
                    switch (importSourceType)
                    {
                        case SourceType.ClientDataBase:
                            resultEntity = await _clientDbService.ImportEntityAsNewAsync(existEntity, importEntity,
                                entityNameProperty, parent, cancellationToken);
                            break;
                        case SourceType.ServerDatabase:
                            resultEntity = await _serverDbService.ImportEntityAsNewAsync(existEntity, importEntity,
                                entityNameProperty, parent, cancellationToken);
                            break;
                    }
                }
                if (conflictAction == ConflictAction.Skip)
                {
                    resultEntity = existEntity;
                }
            }
        }
        else
        {
            var existEntity = await GetEntityByGuidAsync(dbSet, entityGuid, cancellationToken);
            if (existEntity is not null)
            {
                conflictAction = ConflictAction.Skip;
                resultEntity = existEntity;
            }
            else
            {
                conflictAction = ConflictAction.ImportAsNew;
                resultEntity = importSourceType switch
                {
                    SourceType.ClientDataBase => await _clientDbService.ImportNewAsync<TEntity, object>(importEntity,
                        parent, cancellationToken),
                    SourceType.ServerDatabase => await _serverDbService.ImportNewAsync<TEntity, object>(importEntity,
                        parent, cancellationToken)
                };
            }
        }

        importReport.AddEntry(importEntityType, conflictAction, GetPropertyValue<int>(resultEntity, "Id"),
            GetPropertyValue<string>(resultEntity, entityNameProperty)!,
            GetPropertyValue<Guid>(resultEntity, "Guid"));
        return resultEntity;
    }
    
    private async Task<AppCategory> ImportParentCategoriesAsync(ImportReportResponseDto importReport,
        EntityType importEntityType, SourceType importSourceType, string? entityName, Guid entityGuid, string? entityNameProperty, 
        Dictionary<EntityType, List<ConflictResolveModel>>? conflicts, DbSet<AppCategory> dbSet, AppCategoryExportModel importEntity, 
        CancellationToken cancellationToken = default)
    {
        AppCategory? parent = null;
        if (importEntity.Parent is not null)
        {
            parent = await ImportParentCategoriesAsync(importReport, importEntityType, importSourceType, entityName, 
                entityGuid, entityNameProperty, conflicts, dbSet, importEntity, cancellationToken);
        }
        
        return await ResolveConflictAsync(importReport, importEntityType, importSourceType, entityName, entityGuid,
            entityNameProperty, conflicts, dbSet, importEntity, cancellationToken, parent);
    }
    
    public async Task<TEntity?> GetExistingEntityAsync<TEntity>(SourceType importSourceType, 
        int entityId, DbSet<TEntity> dbSet, CancellationToken cancellationToken) 
        where TEntity : class
    {
        return importSourceType switch
        {
            SourceType.ClientDataBase => await _clientDbService.GetDbEntityAsync(entityId, dbSet, cancellationToken, true),
            SourceType.ServerDatabase => await _serverDbService.GetDbEntityAsync(entityId, dbSet, cancellationToken, true),
            _ => throw new ArgumentOutOfRangeException(nameof(importSourceType), importSourceType, null)
        };
    }
    
}
