using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Auth;

namespace SistemaGestaoMembros.Application.Interfaces;

/// <summary>
/// Interface do serviço de autenticação
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Realiza o login do usuário
    /// </summary>
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, string? ipCliente = null, string? userAgent = null);

    /// <summary>
    /// Registra um novo usuário
    /// </summary>
    Task<Result<LoginResponse>> RegistrarAsync(RegistrarUsuarioRequest request, string? ipCliente = null, string? userAgent = null);

    /// <summary>
    /// Altera a senha do usuário
    /// </summary>
    Task<Result> AlterarSenhaAsync(int usuarioId, AlterarSenhaRequest request);

    /// <summary>
    /// Valida um token JWT
    /// </summary>
    Task<Result<bool>> ValidarTokenAsync(string token);

    /// <summary>
    /// Renova o access token usando um refresh token
    /// </summary>
    Task<Result<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request, string? ipCliente = null, string? userAgent = null);

    /// <summary>
    /// Revoga um refresh token
    /// </summary>
    Task<Result> RevogarTokenAsync(string refreshToken);

    /// <summary>
    /// Inicia o processo de recuperação de senha
    /// </summary>
    Task<Result> EsqueciSenhaAsync(EsqueciSenhaRequest request);

    /// <summary>
    /// Redefine a senha usando o token de reset
    /// </summary>
    Task<Result> RedefinirSenhaAsync(RedefinirSenhaRequest request);
}
