using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestaoMembros.Application.DTOs.Auth;
using SistemaGestaoMembros.Application.Interfaces;
using System.Security.Claims;

namespace SistemaGestaoMembros.API.Controllers;

/// <summary>
/// Controller de autenticação
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService ?? throw new ArgumentNullException(nameof(authService));
    }

    /// <summary>
    /// Realiza o login do usuário
    /// </summary>
    /// <param name="request">Dados de login</param>
    /// <returns>Token JWT e informações do usuário</returns>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var ipCliente = ObterIpCliente();
        var userAgent = ObterUserAgent();

        var resultado = await _authService.LoginAsync(request, ipCliente, userAgent);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return Ok(resultado.Dados);
    }

    /// <summary>
    /// Registra um novo usuário
    /// </summary>
    /// <param name="request">Dados do novo usuário</param>
    /// <returns>Token JWT e informações do usuário</returns>
    [HttpPost("registrar")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Registrar([FromBody] RegistrarUsuarioRequest request)
    {
        var ipCliente = ObterIpCliente();
        var userAgent = ObterUserAgent();

        var resultado = await _authService.RegistrarAsync(request, ipCliente, userAgent);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return CreatedAtAction(nameof(Login), resultado.Dados);
    }

    /// <summary>
    /// Altera a senha do usuário autenticado
    /// </summary>
    /// <param name="request">Dados para alteração de senha</param>
    /// <returns>Resultado da operação</returns>
    [HttpPut("alterar-senha")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AlterarSenha([FromBody] AlterarSenhaRequest request)
    {
        // Obter ID do usuário autenticado do token JWT
        var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (usuarioIdClaim == null || !int.TryParse(usuarioIdClaim.Value, out int usuarioId))
            return Unauthorized("Usuário não autenticado");

        var resultado = await _authService.AlterarSenhaAsync(usuarioId, request);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return Ok(new { mensagem = "Senha alterada com sucesso" });
    }

    /// <summary>
    /// Obtém informações do usuário autenticado
    /// </summary>
    /// <returns>Informações do usuário</returns>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult ObterUsuarioAutenticado()
    {
        var usuarioId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var nome = User.FindFirst(ClaimTypes.Name)?.Value;
        var email = User.FindFirst(ClaimTypes.Email)?.Value;
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new
        {
            id = usuarioId,
            nome,
            email,
            roles
        });
    }

    /// <summary>
    /// Valida se o token JWT é válido
    /// </summary>
    /// <returns>Resultado da validação</returns>
    [HttpGet("validar-token")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult ValidarToken()
    {
        return Ok(new { valido = true, mensagem = "Token válido" });
    }

    /// <summary>
    /// Renova o access token usando refresh token
    /// </summary>
    /// <param name="request">Refresh token</param>
    /// <returns>Novo access token e refresh token</returns>
    [HttpPost("refresh-token")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var ipCliente = ObterIpCliente();
        var userAgent = ObterUserAgent();

        var resultado = await _authService.RefreshTokenAsync(request, ipCliente, userAgent);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return Ok(resultado.Dados);
    }

    /// <summary>
    /// Revoga um refresh token
    /// </summary>
    /// <param name="request">Refresh token a ser revogado</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("revogar-token")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RevogarToken([FromBody] RefreshTokenRequest request)
    {
        var resultado = await _authService.RevogarTokenAsync(request.RefreshToken);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return Ok(new { mensagem = "Token revogado com sucesso" });
    }

    /// <summary>
    /// Inicia o processo de recuperação de senha
    /// </summary>
    /// <param name="request">Email do usuário</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("esqueci-senha")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> EsqueciSenha([FromBody] EsqueciSenhaRequest request)
    {
        var resultado = await _authService.EsqueciSenhaAsync(request);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return Ok(new { mensagem = "Se o email estiver cadastrado, você receberá um link para redefinir sua senha" });
    }

    /// <summary>
    /// Redefine a senha usando token de reset
    /// </summary>
    /// <param name="request">Token e nova senha</param>
    /// <returns>Resultado da operação</returns>
    [HttpPost("redefinir-senha")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RedefinirSenha([FromBody] RedefinirSenhaRequest request)
    {
        var resultado = await _authService.RedefinirSenhaAsync(request);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return Ok(new { mensagem = "Senha redefinida com sucesso" });
    }

    #region Métodos Auxiliares

    /// <summary>
    /// Obtém o endereço IP do cliente
    /// </summary>
    private string? ObterIpCliente()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }

    /// <summary>
    /// Obtém o User-Agent do cliente
    /// </summary>
    private string? ObterUserAgent()
    {
        return Request.Headers["User-Agent"].FirstOrDefault();
    }

    #endregion
}
