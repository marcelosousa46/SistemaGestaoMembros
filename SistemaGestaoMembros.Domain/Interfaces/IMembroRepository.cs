using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface específica para o repositório de Membros
/// </summary>
public interface IMembroRepository : IRepository<Membro>
{
    /// <summary>
    /// Obtém um membro por CPF
    /// </summary>
    Task<Membro?> ObterPorCpfAsync(string cpf);

    /// <summary>
    /// Obtém um membro por código
    /// </summary>
    Task<Membro?> ObterPorCodigoAsync(string codigo);

    /// <summary>
    /// Obtém membros por status
    /// </summary>
    Task<IEnumerable<Membro>> ObterPorStatusAsync(StatusMembro status);

    /// <summary>
    /// Busca membros por nome
    /// </summary>
    Task<IEnumerable<Membro>> BuscarPorNomeAsync(string nome);

    /// <summary>
    /// Verifica se já existe um membro com o CPF informado
    /// </summary>
    Task<bool> ExisteCpfAsync(string cpf);

    /// <summary>
    /// Verifica se já existe um membro com o código informado
    /// </summary>
    Task<bool> ExisteCodigoAsync(string codigo);
}
