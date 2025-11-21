using System.Diagnostics;
using AutoMapper;
using Gizmo.DAL.Entities;
using GizmoAppDataFlow.Models;
using SharedLib;
using TaskType = GizmoAppDataFlow.Models.Enums.TaskType;

namespace GizmoAppDataFlow.Mappings
{
    public class ExportMappingProfile : Profile
    {
        public ExportMappingProfile()
        {
            CreateMap<App, AppExportModel>()
                .ForMember(dest => dest.Category, opt => 
                    opt.MapFrom(src => src.AppCategory))
                .ForMember(dest => dest.Developer, opt => 
                    opt.MapFrom(src => src.Developer))
                .ForMember(dest => dest.Publisher, opt => 
                    opt.MapFrom(src => src.Publisher))
                .ForMember(dest => dest.Groups, opt => 
                    opt.MapFrom(src => src.AppGroups))
                .ForMember(dest => dest.Links, opt => 
                    opt.MapFrom(src => src.AppLinks))
                .ForMember(dest => dest.Exes, opt => 
                    opt.MapFrom(src => src.AppExes))
                .ForMember(dest => dest.ImageBytes, opt => 
                    opt.MapFrom(src => src.Image.Image));
            
            CreateMap<AppExportModel, App>()
                .ForMember(dest => dest.AppCategoryId, opt => 
                    opt.MapFrom(src => src.ApplicationCategoryId))
                .ForMember(dest => dest.AppCategory, opt => 
                    opt.Ignore())
                .ForMember(dest => dest.DeveloperId, opt => 
                    opt.MapFrom(src => src.DeveloperId))
                .ForMember(dest => dest.Developer, opt => 
                    opt.Ignore())
                .ForMember(dest => dest.PublisherId, opt => 
                    opt.MapFrom(src => src.PublisherId))
                .ForMember(dest => dest.Publisher, opt => 
                    opt.Ignore())
                .ForMember(dest => dest.AppGroups, opt => 
                    opt.Ignore())
                .ForMember(dest => dest.AppLinks, opt => 
                    opt.Ignore())
                .ForMember(dest => dest.AppExes, opt => 
                    opt.Ignore());

            CreateMap<AppExe, AppExeExportModel>()
                .ForMember(dest => dest.ImageBytes, opt => 
                    opt.MapFrom(src => src.Image.Image))
                .ForMember(dest => dest.CdImages, opt => 
                    opt.MapFrom(src => src.AppExeCdImages))
                .ForMember(dest => dest.Deployments, opt => 
                    opt.MapFrom(src => src.Deployments))
                .ForMember(dest => dest.Licenses, opt => 
                    opt.MapFrom(src => src.Licenses))
                .ForMember(dest => dest.PersonalFiles, opt => 
                    opt.MapFrom(src => src.PersonalFiles))
                .ForMember(dest => dest.MaxUsers, opt => 
                    opt.MapFrom(src => src.MaxUsers))
                .ForMember(dest => dest.Tasks, opt => 
                    opt.MapFrom(src => src.Tasks));

            CreateMap<AppExeExportModel, AppExe>()
                .ForMember(dest => dest.AppId, opt => 
                    opt.MapFrom(src => src.ApplicationId))
                .ForMember(dest => dest.AppExeCdImages, opt => 
                    opt.Ignore())
                .ForMember(dest => dest.Deployments, opt => 
                    opt.Ignore())
                .ForMember(dest => dest.Licenses, opt => 
                    opt.Ignore())
                .ForMember(dest => dest.PersonalFiles, opt => 
                    opt.Ignore())
                .ForMember(dest => dest.MaxUsers, opt => 
                    opt.Ignore())
                .ForMember(dest => dest.Tasks, opt => 
                    opt.Ignore());
            
            CreateMap<AppCategory, AppCategoryExportModel>()
                .ForMember(dest => dest.Parent, opt => 
                    opt.MapFrom(src => src.Parent)).ReverseMap();

            CreateMap<AppEnterprise, AppEnterpriseExportModel>().ReverseMap();
            
            CreateMap<AppGroupApp, AppGroupExportModel>()
                .IncludeMembers(src => src.AppGroup).ReverseMap();
            CreateMap<AppGroup, AppGroupExportModel>().ReverseMap();
            CreateMap<AppGroupExportModel, AppGroupApp>()
                .ForMember(dest => dest.AppId, opt => 
                    opt.MapFrom(src => src.ApplicationId));
            
            CreateMap<AppLink, AppLinkExportModel>();
            CreateMap<AppLinkExportModel, AppLink>()
                .ForMember(dest => dest.AppId, opt => 
                    opt.MapFrom(src => src.ApplicationId));
            
            CreateMap<AppExeCdImage, AppExeCdImageExportModel>().ReverseMap();
            
            CreateMap<AppExeDeployment, AppExeDeploymentExportModel>()
                .IncludeMembers(src => src.Deployment).ReverseMap();
            CreateMap<Deployment, AppExeDeploymentExportModel>().ReverseMap();
            
            CreateMap<AppExeLicense, AppExeLicenseExportModel>()
                .IncludeMembers(src => src.License).ReverseMap();
            CreateMap<License, AppExeLicenseExportModel>().ReverseMap();
            
            CreateMap<AppExePersonalFile, AppExePersonalFileExportModel>()
                .IncludeMembers(src => src.PersonalFile).ReverseMap();
            CreateMap<PersonalFile, AppExePersonalFileExportModel>()
                .ForMember(dest => dest.DirectoryOptions, opt =>
                    opt.MapFrom(src => new PersonalFileDirectoryOptions
                    {
                        IncludeFiles = src.IncludeFiles,
                        IncludeDirectories = src.IncludeDirectories,
                        ExcludeFiles = src.ExcludeFiles,
                        ExcludeDirectories = src.ExcludeDirectories
                    }))
                .ReverseMap();
            
            CreateMap<AppExeMaxUser, AppExeMaxUserExportModel>().ReverseMap();
            
            CreateMap<AppExeTask, AppExeTaskExportModel>()
                .ForMember(dest => dest.Guid, opt => 
                    opt.MapFrom(src => src.TaskBase.Guid))
                .ForMember(dest => dest.Name, opt => 
                    opt.MapFrom(src => src.TaskBase.Name))
                .ForMember(dest => dest.TaskType, opt => 
                    opt.MapFrom(src => MapTaskType(src.TaskBase)))
                .ForMember(dest => dest.TaskScript, opt =>
                    opt.MapFrom(src => GetTaskScript(src.TaskBase)))
                .ForMember(dest => dest.TaskJunction, opt =>
                    opt.MapFrom(src => GetTaskJunction(src.TaskBase)))
                .ForMember(dest => dest.TaskNotification, opt =>
                    opt.MapFrom(src => GetTaskNotification(src.TaskBase)))
                .ForMember(dest => dest.TaskProcess, opt =>
                    opt.MapFrom(src => GetTaskProcess(src.TaskBase)));
            
            CreateMap<AppExeTaskExportModel, AppExeTask>();
            
            CreateMap<TaskBase, AppExeTaskJunctionExportModel>().ReverseMap();
            CreateMap<TaskBase, AppExeTaskProcessExportModel>().ReverseMap();
            CreateMap<TaskBase, AppExeTaskNotificationExportModel>().ReverseMap();
            CreateMap<TaskBase, AppExeTaskScriptExportModel>().ReverseMap();
            
            CreateMap<TaskJunction, AppExeTaskJunctionExportModel>().ReverseMap();
            CreateMap<TaskProcess, AppExeTaskProcessExportModel>().ReverseMap();
            CreateMap<TaskNotification, AppExeTaskNotificationExportModel>().ReverseMap();
            CreateMap<TaskScript, AppExeTaskScriptExportModel>().ReverseMap();
            
            CreateMap<AppExeTaskExportModel, TaskJunction?>()
                .ConvertUsing(src => src.TaskJunction != null ? new TaskJunction
                {
                    Options = (TaskJunctionOptionType)src.TaskJunction.Options!,
                    DestinationDirectory = src.TaskJunction.DestinationDirectory,
                    SourceDirectory = src.TaskJunction.SourceDirectory,
                    Name = src.Name,
                    Guid = src.Guid
                } : null);

            CreateMap<AppExeTaskExportModel, TaskProcess?>()
                .ConvertUsing(src => src.TaskProcess != null ? new TaskProcess
                {
                    Arguments = src.TaskProcess.Arguments,
                    Password = src.TaskProcess.Password,
                    Username = src.TaskProcess.Username,
                    FileName = src.TaskProcess.FileName,
                    WorkingDirectory = src.TaskProcess.WorkingDirectory,
                    Name = src.Name,
                    Guid = src.Guid
                } : null);

            CreateMap<AppExeTaskExportModel, TaskNotification?>()
                .ConvertUsing(src => src.TaskNotification != null ? new TaskNotification
                {
                    NotificationOptions = (TaskNotificationOptionType)src.TaskNotification.NotificationOptions!,
                    Message = src.TaskNotification.Message,
                    Title = src.TaskNotification.Title,
                    Name = src.Name,
                    Guid = src.Guid
                } : null);

            CreateMap<AppExeTaskExportModel, TaskScript?>()
                .ConvertUsing(src => src.TaskScript != null ? new TaskScript
                {
                    ScriptType = (ScriptTypes)src.TaskScript.ScriptType!,
                    Data = src.TaskScript.Data,
                    ProcessOptions = src.TaskScript.ProcessOptions,
                    Name = src.Name,
                    Guid = src.Guid
                } : null);
        }

        private static TaskType MapTaskType(TaskBase taskBase)
        {
            return taskBase switch
            {
                TaskJunction => TaskType.Junction,
                TaskNotification => TaskType.Notification,
                TaskScript => TaskType.Script,
                TaskProcess => TaskType.Process,
                _ => TaskType.Unknown
            };
        }
        
        private static TaskScript? GetTaskScript(TaskBase? task) => task as TaskScript;
        private static TaskJunction? GetTaskJunction(TaskBase? task) => task as TaskJunction;
        private static TaskNotification? GetTaskNotification(TaskBase? task) => task as TaskNotification;
        private static TaskProcess? GetTaskProcess(TaskBase? task) => task as TaskProcess;
    }
}
