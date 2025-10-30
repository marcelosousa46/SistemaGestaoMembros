namespace SistemaGestaoMembros.Application.DTOs.Auth;

/// <summary>
/// DTO para requisição de esqueci minha senha
/// </summary>
public class EsqueciSenhaRequest
{
    /// <summary>
    /// Email do usuário
    /// </summary>
    public string Email { get; set; } = string.Empty;
}
