using AutoMapper;
using FocusTracker.Application.DTOs.UserProgress;
using FocusTracker.Domain.Data;
namespace FocusTracker.Application.MappingProfile;

public class UserProgressMappingProfile : Profile
    {
        public UserProgressMappingProfile()
        {
            CreateMap<UserProgress, GetUserProgressDto>()
                .ForCtorParam(nameof(GetUserProgressDto.TotalFocusMinutesEarned),
                    opt => opt.MapFrom(src => src.TotalFocusMinutes));
        }
    }

