namespace SistemaGestaoMembros.Application.DTOs.Auth;

/// <summary>
/// DTO para requisição de renovação de token
/// </summary>
public class RefreshTokenRequest
{
    /// <summary>
    /// Refresh token
    /// </summary>
    public string RefreshToken { get; set; } = string.Empty;
}
