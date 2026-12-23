using AutoMapper;
using FocusTracker.Application.DTOs.FocusSession;
using FocusTracker.Domain.Data;
namespace FocusTracker.Application.MappingProfile;

public class FocusSessionMappingProfile : Profile
{
    public FocusSessionMappingProfile()
    {
        CreateMap<CreateFocusSessionDto, FocusSession>()
            .ForMember(dest => dest.UserId, opt => opt.Ignore());

        CreateMap<FocusSession, GetFocusSessionDto>()
            .ForMember(
                dest => dest.StartedAt,
                opt => opt.MapFrom(src =>
            DateTime.SpecifyKind(src.StartedAt, DateTimeKind.Utc)
            ));
            
        CreateMap<FocusSession, GetFocusSessionsDto>();
    }
}

