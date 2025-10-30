using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface do repositório de Refresh Tokens
/// </summary>
public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    /// <summary>
    /// Obtém um refresh token por token
    /// </summary>
    Task<RefreshToken?> ObterPorTokenAsync(string token);

    /// <summary>
    /// Obtém todos os tokens ativos de um usuário
    /// </summary>
    Task<IEnumerable<RefreshToken>> ObterAtivosPorUsuarioAsync(int usuarioId);

    /// <summary>
    /// Revoga todos os tokens de um usuário
    /// </summary>
    Task RevogarTodosPorUsuarioAsync(int usuarioId);
}
