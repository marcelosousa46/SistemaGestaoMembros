namespace SistemaGestaoMembros.Application.DTOs.Auth;

/// <summary>
/// DTO para requisição de alteração de senha
/// </summary>
public class AlterarSenhaRequest
{
    /// <summary>
    /// Senha atual do usuário
    /// </summary>
    public string SenhaAtual { get; set; } = string.Empty;

    /// <summary>
    /// Nova senha
    /// </summary>
    public string NovaSenha { get; set; } = string.Empty;

    /// <summary>
    /// Confirmação da nova senha
    /// </summary>
    public string ConfirmarNovaSenha { get; set; } = string.Empty;
}
