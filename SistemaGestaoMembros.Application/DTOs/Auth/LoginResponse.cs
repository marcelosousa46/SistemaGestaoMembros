namespace SistemaGestaoMembros.Application.DTOs.Auth;

/// <summary>
/// DTO para resposta de login
/// </summary>
public class LoginResponse
{
    /// <summary>
    /// Token JWT
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Refresh Token para renovação
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>
    /// Data de expiração do token
    /// </summary>
    public DateTime Expiracao { get; set; }

    /// <summary>
    /// Data de expiração do refresh token
    /// </summary>
    public DateTime ExpiracaoRefreshToken { get; set; }

    /// <summary>
    /// Nome do usuário
    /// </summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Email do usuário
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Roles do usuário
    /// </summary>
    public List<string> Roles { get; set; } = new();
}
