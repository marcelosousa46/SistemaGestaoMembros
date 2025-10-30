using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface específica para o repositório de Resgates
/// </summary>
public interface IResgateRepository : IRepository<Resgate>
{
    /// <summary>
    /// Obtém resgates por membro
    /// </summary>
    Task<IEnumerable<Resgate>> ObterPorMembroAsync(int membroId);

    /// <summary>
    /// Obtém resgates por status
    /// </summary>
    Task<IEnumerable<Resgate>> ObterPorStatusAsync(StatusResgate status);

    /// <summary>
    /// Obtém resgates por período
    /// </summary>
    Task<IEnumerable<Resgate>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);
}
