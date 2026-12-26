using AutoMapper;
using FocusTracker.Application.DTOs.Blueprint;
using FocusTracker.Domain.Data;
namespace FocusTracker.Application.MappingProfile;

public class BlueprrintMappingProfile : Profile
    {
        public BlueprrintMappingProfile()
        {
            CreateMap<Blueprint, GetBlueprintDto>()
                .ForCtorParam(nameof(GetBlueprintDto.PriceInMinutes),
                    opt => opt.MapFrom(src => src.PriceInMinutes));

            CreateMap<UserBlueprint, GetUserBlueprintDto>()
                .ConstructUsing(src => new GetUserBlueprintDto(
                    src.Id,
                    src.BlueprintId,
                    src.Blueprints.Name,
                    src.UnlockedAt
                ));

            CreateMap<CreateBlueprintDto, Blueprint>()
                    .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Blueprint, UpdateBlueprintDto>();
            CreateMap<UpdateBlueprintDto, Blueprint>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());
        }
    }

