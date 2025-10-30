using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface específica para o repositório de Planos
/// </summary>
public interface IPlanoRepository : IRepository<Plano>
{
    /// <summary>
    /// Obtém todos os planos ativos
    /// </summary>
    Task<IEnumerable<Plano>> ObterAtivoAsync();

    /// <summary>
    /// Obtém um plano por nome
    /// </summary>
    Task<Plano?> ObterPorNomeAsync(string nome);
}
