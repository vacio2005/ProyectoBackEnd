using AutoMapper;
using FinanzasPersonalesMVC.DTOs;
using FinanzasPersonalesMVC.Models;

namespace FinanzasPersonalesMVC.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Gasto, GastoDto>().ReverseMap();
            CreateMap<GastoCreateDto, Gasto>()
                .ForMember(dest => dest.Fecha, opt => opt.MapFrom(src => src.Fecha ?? DateTime.Now));
            CreateMap<GastoUpdateDto, Gasto>().ReverseMap();
        }
    }
}
