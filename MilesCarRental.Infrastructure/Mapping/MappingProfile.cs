using AutoMapper;
using MilesCarRental.Shared.DTOs.Geo;
using InfraLocalidad = MilesCarRental.Infrastructure.Persistence.Localidad;
using InfraBarrio = MilesCarRental.Infrastructure.Persistence.Barrio;

namespace MilesCarRental.Infrastructure.Mapping;

public sealed class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<InfraLocalidad, LocalidadDto>()
            .ForMember(d => d.CiudadNombre, opt => opt.MapFrom(s => s.Ciudad.Nombre));
        CreateMap<InfraBarrio, BarrioDto>()
            .ForMember(d => d.LocalidadNombre, opt => opt.MapFrom(s => s.Localidad.Nombre));
    }
}
