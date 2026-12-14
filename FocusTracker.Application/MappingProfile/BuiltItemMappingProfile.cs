using AutoMapper;
using FocusTracker.Application.DTOs.BuiltItem;
using FocusTracker.Domain.Data;
namespace FocusTracker.Application.MappingProfile;

    public class BuiltItemMappingProfile : Profile
    {
        public BuiltItemMappingProfile()
        {
            CreateMap<CreateBuiltItemDto, BuiltItem>()
                .ForMember(dest => dest.UserBLueprintId, opt => opt.Ignore());

            CreateMap<BuiltItem, GetBuiltItemDto>()
                .ForMember(dest => dest.UserBlueprintId,
                    opt => opt.MapFrom(src => src.UserBLueprintId))
                .ForMember(dest => dest.BlueprintName,
                    opt => opt.MapFrom(src => src.UserBlueprint!.Blueprints.Name));
        }
    }

