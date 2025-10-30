using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Plano;

namespace SistemaGestaoMembros.Application.Interfaces;

/// <summary>
/// Interface para serviços relacionados a planos
/// </summary>
public interface IPlanoService
{
    /// <summary>
    /// Obtém todos os planos cadastrados
    /// </summary>
    Task<Result<IEnumerable<PlanoResponse>>> ObterTodosAsync();

    /// <summary>
    /// Obtém apenas os planos ativos
    /// </summary>
    Task<Result<IEnumerable<PlanoResponse>>> ObterAtivosAsync();

    /// <summary>
    /// Obtém um plano por ID
    /// </summary>
    Task<Result<PlanoResponse>> ObterPorIdAsync(int id);

    /// <summary>
    /// Cria um novo plano
    /// </summary>
    Task<Result<PlanoResponse>> CriarAsync(CriarPlanoRequest request);

    /// <summary>
    /// Atualiza um plano existente
    /// </summary>
    Task<Result<PlanoResponse>> AtualizarAsync(AtualizarPlanoRequest request);

    /// <summary>
    /// Ativa um plano
    /// </summary>
    Task<Result> AtivarAsync(int id);

    /// <summary>
    /// Desativa um plano
    /// </summary>
    Task<Result> DesativarAsync(int id);

    /// <summary>
    /// Exclui um plano (se não houver dependências)
    /// </summary>
    Task<Result> ExcluirAsync(int id);
}
