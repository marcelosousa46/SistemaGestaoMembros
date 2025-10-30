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
    Task<IEnumerable<Plano>> ObterAtivosAsync();

    /// <summary>
    /// Obtém um plano por nome
    /// </summary>
    Task<Plano?> ObterPorNomeAsync(string nome);

    /// <summary>
    /// Verifica se o plano possui membros vinculados
    /// </summary>
    Task<bool> TemMembrosVinculadosAsync(int planoId);
}
