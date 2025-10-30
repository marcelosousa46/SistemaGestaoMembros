using AutoMapper;
using SistemaGestaoMembros.Application.DTOs.Fidelidade;
using SistemaGestaoMembros.Application.DTOs.Membro;
using SistemaGestaoMembros.Application.DTOs.Mensalidade;
using SistemaGestaoMembros.Application.DTOs.Plano;
using SistemaGestaoMembros.Application.DTOs.Recibo;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.ValueObjects;

namespace SistemaGestaoMembros.Application.Mappings;

/// <summary>
/// Perfil de mapeamento do AutoMapper
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Membro
        CreateMap<Membro, MembroResponse>()
            .ForMember(dest => dest.CPF, opt => opt.MapFrom(src => src.CPF.Valor))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email.Valor));

        CreateMap<CriarMembroRequest, Membro>()
            .ForMember(dest => dest.CPF, opt => opt.MapFrom(src => Cpf.Criar(src.CPF)))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => Email.Criar(src.Email)))
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // Plano
        CreateMap<Plano, PlanoResponse>();
        CreateMap<PlanoRequest, Plano>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // Mensalidade
        CreateMap<Mensalidade, MensalidadeResponse>()
            .ForMember(dest => dest.NomeMembro, opt => opt.MapFrom(src => src.Membro.Nome))
            .ForMember(dest => dest.NomePlano, opt => opt.MapFrom(src => src.Plano.Nome));

        CreateMap<CriarMensalidadeRequest, Mensalidade>()
            .ForMember(dest => dest.Id, opt => opt.Ignore());

        // Recibo
        CreateMap<Recibo, ReciboResponse>()
            .ForMember(dest => dest.NomeMembro, opt => opt.MapFrom(src => src.Membro.Nome))
            .ForMember(dest => dest.Itens, opt => opt.MapFrom(src => src.Itens));

        CreateMap<ReciboItem, ItemReciboResponse>();

        // Programa de Fidelidade
        CreateMap<ProgramaFidelidade, ProgramaFidelidadeResponse>()
            .ForMember(dest => dest.NomeMembro, opt => opt.MapFrom(src => src.Membro.Nome));

        // Recompensa
        CreateMap<Recompensa, RecompensaResponse>()
            .ForMember(dest => dest.EstaDisponivel, opt => opt.MapFrom(src => src.EstaDisponivel()));
    }
}
