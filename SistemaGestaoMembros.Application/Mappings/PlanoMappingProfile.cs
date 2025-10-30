using AutoMapper;
using SistemaGestaoMembros.Application.DTOs.Plano;
using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Application.Mappings;

/// <summary>
/// Profile de mapeamento para Plano
/// </summary>
public class PlanoMappingProfile : Profile
{
    public PlanoMappingProfile()
    {
        CreateMap<Plano, PlanoResponse>();
        CreateMap<CriarPlanoRequest, Plano>();
    }
}
