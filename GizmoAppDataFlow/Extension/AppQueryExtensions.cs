using Gizmo.DAL.Entities;
using GizmoAppDataFlow.Dtos;
using Microsoft.EntityFrameworkCore;

namespace GizmoAppDataFlow.Extension;

public static class AppQueryExtensions
{
    public static IQueryable<App> IncludeAppDetails(this IQueryable<App> query, ExportConditions.ExportConditionsItem.ExportConditionsItemExe exe)
    {
        return query
            .Include(a => a.Image)
            .Include(a => a.AppCategory)
                .ThenInclude(ac => ac.Parent)
            .Include(a => a.AppGroups)
                .ThenInclude(ga => ga.AppGroup)
            .Include(a => a.AppLinks)
            .Include(a => a.Publisher)
            .Include(a => a.Developer)
            .Include(a => a.AppExes.Where(ae => ae.Id == exe.AppExeId))
                .ThenInclude(ae => ae.Image)
            .Include(a => a.AppExes.Where(ae => ae.Id == exe.AppExeId))
                .ThenInclude(ae => ae.PersonalFiles.Where(pf => exe.PersonalFileIds.Contains(pf.PersonalFileId)))
            .Include(a => a.AppExes.Where(ae => ae.Id == exe.AppExeId))
                .ThenInclude(ae => ae.Licenses.Where(l => exe.LicenceIds.Contains(l.LicenseId)))
            .Include(a => a.AppExes.Where(ae => ae.Id == exe.AppExeId))
                .ThenInclude(ae => ae.Deployments.Where(d => exe.DeploymentIds.Contains(d.DeploymentId)))
            .Include(a => a.AppExes.Where(ae => ae.Id == exe.AppExeId))
                .ThenInclude(ae => ae.AppExeCdImages.Where(ci => exe.CdImageIds.Contains(ci.Id)))
            .Include(a => a.AppExes.Where(ae => ae.Id == exe.AppExeId))
                .ThenInclude(ae => ae.Tasks.Where(t => exe.TaskIds.Contains(t.TaskBaseId)));
    }

    public static IQueryable<App> IncludeAllAppDetails(this IQueryable<App> query)
    {
        return query
            .Include(a => a.Image)
            .Include(a => a.AppCategory)
                .ThenInclude(ac => ac.Parent)
            .Include(a => a.AppGroups)
                .ThenInclude(ga => ga.AppGroup)
            .Include(a => a.AppLinks)
            .Include(a => a.Publisher)
            .Include(a => a.Developer)
            .Include(a => a.AppExes)
                .ThenInclude(ae => ae.Image)
            .Include(a => a.AppExes)
                .ThenInclude(ae => ae.PersonalFiles)
                .ThenInclude(pf => pf.PersonalFile)
            .Include(a => a.AppExes)
                .ThenInclude(ae => ae.Licenses)
                .ThenInclude(l => l.License)
            .Include(a => a.AppExes)
                .ThenInclude(ae => ae.Deployments)
                .ThenInclude(d => d.Deployment)
            .Include(a => a.AppExes)
                .ThenInclude(ae => ae.AppExeCdImages)
            .Include(a => a.AppExes)
                .ThenInclude(ae => ae.Tasks)
                .ThenInclude(t => t.TaskBase);
    }
}