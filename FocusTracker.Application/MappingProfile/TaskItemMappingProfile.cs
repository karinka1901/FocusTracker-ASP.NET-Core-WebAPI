using AutoMapper;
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
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
    }
}

