using AutoMapper;
using FocusTracker.Application.DTOs.FocusSession;
using FocusTracker.Application.DTOs.TaskItem;
using FocusTracker.Domain.Data;
namespace FocusTracker.Application.MappingProfile;

public class TaskItemMappingProfile : Profile
{
    public TaskItemMappingProfile()
    {
        CreateMap<CreateTaskDto, TaskItem>()
            .ForMember(dest => dest.UserId, opt => opt.Ignore());

        CreateMap<TaskItem, GetTaskDto>();
        CreateMap<TaskItem, GetTasksDto>();

        CreateMap<UpdateTaskDto, TaskItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.UserId, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.IsCompleted, opt => opt.Ignore());
    }
}

public class FocusSessionMappingProfile : Profile
{
    public FocusSessionMappingProfile()
    {
        CreateMap<CreateFocusSessionDto, FocusSession>()
            .ForMember(dest => dest.UserId, opt => opt.Ignore());

        CreateMap<FocusSession, GetFocusSessionDto>();
        CreateMap<FocusSession, GetFocusSessionsDto>();

        
    }
}
