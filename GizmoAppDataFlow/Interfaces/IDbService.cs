using GizmoAppDataFlow.Dtos;
using GizmoAppDataFlow.Models;

namespace GizmoAppDataFlow.Interfaces;

public interface IDbService
{
    Task<TEntity> ImportNewAsync<TEntity, TImport>(TImport importEntity, object? parent,
        CancellationToken cancellationToken = default)
        where TEntity : class
        where TImport : class;

    Task<TEntity> ImportEntityAsNewAsync<TEntity, TImport>(TEntity existEntity, TImport importEntity,
        string? entityNameProperty, object? parent, CancellationToken cancellationToken = default)
        where TEntity : class
        where TImport : class;

    Task<TEntity> ReplaceEntityAsync<TEntity, TImport>(TEntity existEntity, TImport importEntity,
        string? entityNameProperty, object? parent, CancellationToken cancellationToken = default)
        where TEntity : class
        where TImport : class;

    Task<TEntity> UpdateEntityAsync<TEntity>(TEntity existEntity, CancellationToken cancellationToken = default,
        params object[] parameters)
        where TEntity : class;

    Task<T?> GetDbEntityAsync<T>(int entityId, IQueryable<T> dbSet, CancellationToken cancellationToken = default, 
        bool withTracking = false) where T : class;

    Task<List<AppExportModel>> GetAppsByConditionsFromDbAsync(ExportConditions exportConditions,
        CancellationToken cancellationToken = default);

    Task<List<AppExportModel>> GetAllAppsFromDbAsync(CancellationToken cancellationToken = default);
}