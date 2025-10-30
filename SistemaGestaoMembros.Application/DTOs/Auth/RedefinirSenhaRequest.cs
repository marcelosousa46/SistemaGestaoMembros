namespace SistemaGestaoMembros.Application.DTOs.Auth;

/// <summary>
/// DTO para requisição de redefinição de senha
/// </summary>
public class RedefinirSenhaRequest
{
    /// <summary>
    /// Token de redefinição
    /// </summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>
    /// Nova senha
    /// </summary>
    public string NovaSenha { get; set; } = string.Empty;

    /// <summary>
    /// Confirmação da nova senha
    /// </summary>
    public string ConfirmarNovaSenha { get; set; } = string.Empty;
}
