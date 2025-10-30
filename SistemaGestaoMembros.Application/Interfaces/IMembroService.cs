using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Membro;
using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Application.Interfaces;

/// <summary>
/// Interface para o serviço de membros
/// </summary>
public interface IMembroService
{
    /// <summary>
    /// Cria um novo membro
    /// </summary>
    Task<Result<MembroResponse>> CriarAsync(CriarMembroRequest request);

    /// <summary>
    /// Atualiza um membro existente
    /// </summary>
    Task<Result<MembroResponse>> AtualizarAsync(AtualizarMembroRequest request);

    /// <summary>
    /// Obtém um membro por ID
    /// </summary>
    Task<Result<MembroResponse>> ObterPorIdAsync(int id);

    /// <summary>
    /// Obtém todos os membros
    /// </summary>
    Task<Result<IEnumerable<MembroResponse>>> ObterTodosAsync();

    /// <summary>
    /// Obtém membros por status
    /// </summary>
    Task<Result<IEnumerable<MembroResponse>>> ObterPorStatusAsync(StatusMembro status);

    /// <summary>
    /// Busca membros por nome
    /// </summary>
    Task<Result<IEnumerable<MembroResponse>>> BuscarPorNomeAsync(string nome);

    /// <summary>
    /// Altera o status de um membro
    /// </summary>
    Task<Result> AlterarStatusAsync(int id, StatusMembro novoStatus);

    /// <summary>
    /// Remove um membro
    /// </summary>
    Task<Result> RemoverAsync(int id);
}
