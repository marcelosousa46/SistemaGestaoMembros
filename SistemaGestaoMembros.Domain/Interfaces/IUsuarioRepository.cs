using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface do repositório de Usuários
/// </summary>
public interface IUsuarioRepository : IRepository<Usuario>
{
    /// <summary>
    /// Obtém um usuário por email
    /// </summary>
    Task<Usuario?> ObterPorEmailAsync(string email);

    /// <summary>
    /// Verifica se já existe um usuário com o email informado
    /// </summary>
    Task<bool> ExisteEmailAsync(string email);

    /// <summary>
    /// Obtém todos os usuários ativos
    /// </summary>
    Task<IEnumerable<Usuario>> ObterAtivosAsync();
}
