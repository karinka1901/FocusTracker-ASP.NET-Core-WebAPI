using AutoMapper;
using FocusTracker.Application.DTOs.Decorations;
using FocusTracker.Application.DTOs.FocusSession;
using FocusTracker.Application.DTOs.TaskItem;
using FocusTracker.Application.DTOs.UserProgress;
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

public class FocusSessionMappingProfile : Profile
{
    public FocusSessionMappingProfile()
    {
        CreateMap<CreateFocusSessionDto, FocusSession>()
            .ForMember(dest => dest.UserId, opt => opt.Ignore());

        CreateMap<FocusSession, GetFocusSessionDto>();
        CreateMap<FocusSession, GetFocusSessionsDto>();  
    }

    public class UserProgressMappingProfile : Profile
    {
        public UserProgressMappingProfile()
        {
            CreateMap<UserProgress, GetUserProgressDto>()
                .ForCtorParam(nameof(GetUserProgressDto.TotalFocusMinutesEarned),
                    opt => opt.MapFrom(src => src.TotalFocusMinutes));



        }
    }

    public class DecorationMappingProfile : Profile
    {
        public DecorationMappingProfile()
        {
            CreateMap<Decoration, GetDecorationDto>()
                .ForCtorParam(nameof(GetDecorationDto.PriceInFocusMinutes),
                    opt => opt.MapFrom(src => src.RequiredMinutes));

            CreateMap<UserDecoration, GetUserDecorationDto>()
                .ForCtorParam(nameof(GetUserDecorationDto.Name),
                    opt => opt.MapFrom(src => src.Decoration.Name));

            CreateMap<CreateDecorationDto, Decoration>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Decoration, UpdateDecorationDto>();
            CreateMap<UpdateDecorationDto, Decoration>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }
}
