using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestaoMembros.Application.DTOs.Audit;
using SistemaGestaoMembros.Application.Interfaces;
using System.Security.Claims;

namespace SistemaGestaoMembros.API.Controllers;

/// <summary>
/// Controller de auditoria
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize] // Autorização específica por endpoint
public class AuditController : ControllerBase
{
    private readonly IAuditService _auditService;

    public AuditController(IAuditService auditService)
    {
        _auditService = auditService ?? throw new ArgumentNullException(nameof(auditService));
    }

    /// <summary>
    /// Obtém logs de auditoria do usuário autenticado
    /// </summary>
    /// <param name="quantidade">Quantidade de registros a retornar</param>
    /// <returns>Lista de logs de auditoria</returns>
    [HttpGet("meus-logs")]
    [Authorize] // Qualquer usuário autenticado pode ver seus próprios logs
    [ProducesResponseType(typeof(IEnumerable<AuditLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ObterMeusLogs([FromQuery] int quantidade = 100)
    {
        var usuarioIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (usuarioIdClaim == null || !int.TryParse(usuarioIdClaim.Value, out int usuarioId))
            return Unauthorized("Usuário não autenticado");

        var resultado = await _auditService.ObterPorUsuarioAsync(usuarioId, quantidade);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return Ok(resultado.Dados);
    }

    /// <summary>
    /// Obtém logs de auditoria de um usuário específico (Admin apenas)
    /// </summary>
    /// <param name="usuarioId">ID do usuário</param>
    /// <param name="quantidade">Quantidade de registros a retornar</param>
    /// <returns>Lista de logs de auditoria</returns>
    [HttpGet("usuario/{usuarioId}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IEnumerable<AuditLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ObterPorUsuario(int usuarioId, [FromQuery] int quantidade = 100)
    {
        var resultado = await _auditService.ObterPorUsuarioAsync(usuarioId, quantidade);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return Ok(resultado.Dados);
    }

    /// <summary>
    /// Obtém logs de auditoria por ação (Admin apenas)
    /// </summary>
    /// <param name="acao">Tipo de ação (Login, Registrar, RefreshToken, etc.)</param>
    /// <param name="quantidade">Quantidade de registros a retornar</param>
    /// <returns>Lista de logs de auditoria</returns>
    [HttpGet("acao/{acao}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IEnumerable<AuditLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ObterPorAcao(string acao, [FromQuery] int quantidade = 100)
    {
        var resultado = await _auditService.ObterPorAcaoAsync(acao, quantidade);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return Ok(resultado.Dados);
    }

    /// <summary>
    /// Obtém logs de auditoria por período (Admin apenas)
    /// </summary>
    /// <param name="dataInicio">Data de início</param>
    /// <param name="dataFim">Data de fim</param>
    /// <returns>Lista de logs de auditoria</returns>
    [HttpGet("periodo")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IEnumerable<AuditLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ObterPorPeriodo(
        [FromQuery] DateTime dataInicio,
        [FromQuery] DateTime dataFim)
    {
        var resultado = await _auditService.ObterPorPeriodoAsync(dataInicio, dataFim);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return Ok(resultado.Dados);
    }

    /// <summary>
    /// Obtém todos os logs de auditoria com paginação (Admin apenas)
    /// </summary>
    /// <param name="pagina">Número da página</param>
    /// <param name="tamanhoPagina">Tamanho da página (máximo 100)</param>
    /// <returns>Lista de logs de auditoria</returns>
    [HttpGet]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IEnumerable<AuditLogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ObterTodos(
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 50)
    {
        var resultado = await _auditService.ObterTodosAsync(pagina, tamanhoPagina);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return Ok(resultado.Dados);
    }
}
