namespace SistemaGestaoMembros.Application.DTOs.Auth;

/// <summary>
/// DTO para requisição de login
/// </summary>
public class LoginRequest
{
    /// <summary>
    /// Email do usuário
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Senha do usuário
    /// </summary>
    public string Senha { get; set; } = string.Empty;
}
