using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface específica para o repositório de Recompensas
/// </summary>
public interface IRecompensaRepository : IRepository<Recompensa>
{
    /// <summary>
    /// Obtém todas as recompensas ativas
    /// </summary>
    Task<IEnumerable<Recompensa>> ObterAtivasAsync();

    /// <summary>
    /// Obtém recompensas disponíveis (ativas e com estoque)
    /// </summary>
    Task<IEnumerable<Recompensa>> ObterDisponiveisAsync();
}
