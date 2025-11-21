using AutoMapper;
using Gizmo.DAL.Contexts;
using Gizmo.DAL.Entities;
using GizmoAppDataFlow.Dtos;
using GizmoAppDataFlow.Extension;
using GizmoAppDataFlow.Interfaces;
using GizmoAppDataFlow.Models;
using Microsoft.EntityFrameworkCore;
using static GizmoAppDataFlow.Helpers.ReflectionHelper;

namespace GizmoAppDataFlow.Service;

public class DbService : IDbService
{
    private readonly IMapper _mapper;
    private readonly ILogger<DbService> _logger;
    private readonly DefaultDbContext _defaultDbContext;

    public DbService(IMapper mapper, ILogger<DbService> logger, DefaultDbContext defaultDbContext)
    {
        _mapper = mapper;
        _logger = logger;
        _defaultDbContext = defaultDbContext;

        InitializeLogger(_logger);
    }

    public async Task<TEntity> ImportNewAsync<TEntity, TImport>(TImport importEntity, object? parent, 
        CancellationToken cancellationToken = default) 
        where TEntity: class  
        where TImport : class
    {
        var newEntity = _mapper.Map<TEntity>(importEntity);
        _defaultDbContext.Entry(newEntity).State = EntityState.Added;
        await _defaultDbContext.SaveChangesAsync(cancellationToken);

        if (parent is not null)
            await SetRelationshipAsync(newEntity, parent, cancellationToken);

        return newEntity;
    }

    public async Task<TEntity> ImportEntityAsNewAsync<TEntity, TImport>(TEntity existEntity, TImport importEntity, 
        string? entityNameProperty, object? parent, CancellationToken cancellationToken = default) 
        where TEntity: class  
        where TImport: class
    {
        var newEntity = _mapper.Map<TEntity>(importEntity);
        SetPropertyValue(newEntity, nameof(Guid), Guid.NewGuid());
        
        if (!string.IsNullOrEmpty(entityNameProperty))
        {
            var entityName = GetPropertyValue<string>(existEntity, entityNameProperty);
            
            if (!string.IsNullOrEmpty(entityName) &&
                string.Equals(entityName, GetPropertyValue<string>(newEntity, entityNameProperty)))
            {
                SetPropertyValue(newEntity, entityNameProperty, IncrementName(entityName));
            }
        }
            
        _defaultDbContext.Entry(newEntity).State = EntityState.Added;
        await _defaultDbContext.SaveChangesAsync(cancellationToken);
        
        if (parent is not null)
            await SetRelationshipAsync(newEntity, parent, cancellationToken);
        
        return newEntity;
    }
    
    public async Task<TEntity> ReplaceEntityAsync<TEntity, TImport>(TEntity existEntity, TImport importEntity, 
        string? entityNameProperty, object? parent, CancellationToken cancellationToken = default) 
        where TEntity: class  
        where TImport: class
    {
        try
        {
            var newEntity = _mapper.Map<TEntity>(importEntity);
            SetPropertyValue(newEntity, nameof(Guid), Guid.NewGuid());

            if (existEntity is App)
                SetPropertyValue(newEntity, "AppCategoryId", GetPropertyValue<int>(existEntity, "AppCategoryId"));

            if (!string.IsNullOrEmpty(entityNameProperty))
                SetPropertyValue(existEntity, entityNameProperty,
                    GetPropertyValue<string>(existEntity, entityNameProperty) + "_old");
            
            _defaultDbContext.Entry(newEntity).State = EntityState.Added;
            await _defaultDbContext.SaveChangesAsync(cancellationToken);
            var createdEntityId = GetPropertyValue<int>(newEntity, "Id");

            if (parent is not null)
                await SetRelationshipAsync(newEntity, parent, cancellationToken);
            
            var entityType = _defaultDbContext.Model.FindEntityType(typeof(TEntity));
            var foreignKeys = entityType.GetReferencingForeignKeys();

            foreach (var foreignKey in foreignKeys)
            {
                var relatedType = foreignKey.DeclaringEntityType.ClrType;
                var setMethod = typeof(DbContext).GetMethod(nameof(DbContext.Set), Type.EmptyTypes)!
                    .MakeGenericMethod(relatedType);
                
                var relatedDbSet = setMethod.Invoke(_defaultDbContext, null);
                if (relatedDbSet is not IQueryable<object> queryableSet) continue;

                List<object> relatedEntities;
                try
                {
                    relatedEntities = await queryableSet.AsNoTracking()
                        .Where(e => EF.Property<int>(e, foreignKey.Properties.First().Name) ==
                            GetPropertyValue<int>(existEntity, "Id"))
                        .ToListAsync(cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, ex.Message);
                    continue;
                }

                var removeMethod = relatedDbSet.GetType().GetMethod(nameof(DbSet<object>.Remove))!;
                var addMethod = relatedDbSet.GetType().GetMethod(nameof(DbSet<object>.Add))!;

                var isJoinTable = IsJoinTable(relatedType);
                
                foreach (var entity in relatedEntities)
                {
                    var relatedEntity = entity;
                    var foreignKeyName = foreignKey.Properties[0].Name;
                    
                    if (isJoinTable)
                    {
                        var newRelatedEntity = Activator.CreateInstance(relatedType);
                        foreach (var prop in relatedType.GetProperties())
                        {
                            if (prop.CanWrite)
                            {
                                var value = prop.GetValue(relatedEntity);
                                prop.SetValue(newRelatedEntity, value);
                            }
                        }
                        
                        var relatedEntityType = _defaultDbContext.Model.FindEntityType(relatedType);
                        var primaryKeys = relatedEntityType?.FindPrimaryKey()?.Properties
                            .Select(p => p.Name)
                            .ToList();
    
                        if (primaryKeys is not null && primaryKeys.Count > 0)
                        {
                            var keyValues = primaryKeys.Select(pk => GetPropertyValue<object>(relatedEntity, pk)).ToArray();
                            var findMethod = relatedDbSet.GetType().GetMethod(nameof(DbSet<object>.FindAsync), new[] { typeof(object[]) });
                            var valueTask = findMethod!.Invoke(relatedDbSet, new object[] { keyValues });
                            var valueTaskType = valueTask.GetType();
                            if (valueTaskType.IsGenericType && valueTaskType.GetGenericTypeDefinition() == typeof(ValueTask<>))
                            {
                                var asTaskMethod = valueTaskType.GetMethod("AsTask");
                                var task = (Task)asTaskMethod!.Invoke(valueTask, null)!;
                                await task.ConfigureAwait(false);

                                var relatedEntryExist = task.GetType().GetProperty("Result")?.GetValue(task);
                                if (relatedEntryExist is null)
                                {
                                    SetPropertyValue(newRelatedEntity!, foreignKeyName, createdEntityId);
                                    addMethod.Invoke(relatedDbSet, [newRelatedEntity]);
                                    removeMethod.Invoke(relatedDbSet, [relatedEntity]);
                                }
                            }
                        }
                    }
                    else
                    {
                        SetPropertyValue(relatedEntity, foreignKeyName, createdEntityId);

                        var existingEntry = _defaultDbContext.ChangeTracker.Entries()
                            .FirstOrDefault(e => e.Entity.GetType() == relatedEntity.GetType() &&
                                e.Property("Id").CurrentValue.Equals(GetPropertyValue<object>(relatedEntity, "Id")));

                        if (existingEntry is not null)
                            relatedEntity = existingEntry.Entity;
                        else
                        {
                            var entry = _defaultDbContext.Entry(relatedEntity);
                            if (entry.State == EntityState.Detached)
                                _defaultDbContext.Attach(relatedEntity);
                        }

                        _defaultDbContext.Entry(relatedEntity).State = EntityState.Modified;
                    }
                    
                    await _defaultDbContext.SaveChangesAsync(cancellationToken);
                }
            }

            _defaultDbContext.Entry(existEntity).State = EntityState.Deleted;
            await _defaultDbContext.SaveChangesAsync(cancellationToken);

            return newEntity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
        }

        return Activator.CreateInstance<TEntity>();
    }

    public async Task<TEntity> UpdateEntityAsync<TEntity>(TEntity existEntity, CancellationToken cancellationToken = default, 
        params object[] parameters)
        where TEntity: class
    {
        if (existEntity is App app)
        {
            foreach (var exe in (parameters as AppExe[])!)
            {
                app.AppExes.Add(exe);
            }
            _defaultDbContext.Entry(existEntity).State = EntityState.Modified;
            await _defaultDbContext.SaveChangesAsync(cancellationToken);
        }
        return existEntity;
    }
    
    public async Task<T?> GetDbEntityAsync<T>(int entityId, IQueryable<T> dbSet, 
        CancellationToken cancellationToken = default, bool withTracking = false) where T : class
    {
        var configuredDbContext = withTracking ? dbSet : dbSet.AsNoTracking();
        return await configuredDbContext.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == entityId, 
            cancellationToken);
    }
    
    public async Task<List<AppExportModel>> GetAppsByConditionsFromDbAsync(ExportConditions exportConditions, 
        CancellationToken cancellationToken = default)
    {
        var appList = new List<AppExportModel>();

        foreach (var item in exportConditions.Items)
        {
            foreach (var exe in item.Exes)
            {
                var app = await _defaultDbContext.Applications
                    .AsNoTracking()
                    .IncludeAppDetails(exe)
                    .FirstOrDefaultAsync(a => a.Id == item.AppId, cancellationToken);
                if (app != null) appList.Add(_mapper.Map<AppExportModel>(app));
            }
        }
        return appList;
    }

    public async Task<List<AppExportModel>> GetAllAppsFromDbAsync(CancellationToken cancellationToken = default)
    {
        var appList = _defaultDbContext.Applications
            .AsNoTracking()
            .IncludeAllAppDetails();

        return await _mapper.ProjectTo<AppExportModel>(appList).ToListAsync(cancellationToken);
    }
    
    private async Task SetRelationshipAsync(object entity, object parent, CancellationToken cancellationToken = default) 
    {
        var relationType = GetRelationshipEntityType(entity.GetType(), parent.GetType());

        if (relationType != null)
        {
            var relationEntity = Activator.CreateInstance(relationType);
            if (relationEntity != null)
            {
                var entityIdProp = relationType.GetProperty($"{entity.GetType().Name}Id");
                var parentIdProp = relationType.GetProperty($"{parent.GetType().Name}Id");

                var entityId = GetPropertyValue<int>(entity, "Id");
                var parentId = GetPropertyValue<int>(parent, "Id");

                entityIdProp?.SetValue(relationEntity, entityId);
                parentIdProp?.SetValue(relationEntity, parentId);

                var setMethod = _defaultDbContext.GetType()
                    .GetMethods()
                    .FirstOrDefault(m => m.Name == nameof(DbContext.Set) && m.GetParameters().Length == 0);

                if (setMethod != null)
                {
                    var genericSetMethod = setMethod.MakeGenericMethod(relationType);
                    var relationDbSet = genericSetMethod.Invoke(_defaultDbContext, null);

                    relationDbSet?.GetType()
                        .GetMethod(nameof(DbContext.Add))?
                        .Invoke(relationDbSet, [relationEntity]);

                    await _defaultDbContext.SaveChangesAsync(cancellationToken);
                }
            }
        }
    } 
    
    private Type? GetRelationshipEntityType(Type mainEntityType, Type relatedEntityType)
    {
        var model = _defaultDbContext.Model;

        foreach (var entityType in model.GetEntityTypes())
        {
            var properties = entityType.GetNavigations().Select(p => p.ClrType).ToList();

            if (properties.Contains(mainEntityType) && properties.Contains(relatedEntityType))
            {
                return entityType.ClrType;
            }
        }

        return null;
    }
    
    private bool IsJoinTable(Type entityType)
    {
        var entityTypeModel = _defaultDbContext.Model.FindEntityType(entityType);
        if (entityTypeModel == null)
            return false;

        var primaryKeys = entityTypeModel.FindPrimaryKey()?.Properties;
        return primaryKeys != null && primaryKeys.Count > 1;
    }
}