using Microsoft.AspNetCore.Mvc;
using SistemaGestaoMembros.Application.DTOs.Fidelidade;
using SistemaGestaoMembros.Application.Interfaces;

namespace SistemaGestaoMembros.API.Controllers;

/// <summary>
/// Controller para gerenciamento do programa de fidelidade
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class FidelidadeController : ControllerBase
{
    private readonly IFidelidadeService _fidelidadeService;

    public FidelidadeController(IFidelidadeService fidelidadeService)
    {
        _fidelidadeService = fidelidadeService ?? throw new ArgumentNullException(nameof(fidelidadeService));
    }

    /// <summary>
    /// Obtém o programa de fidelidade de um membro
    /// </summary>
    [HttpGet("membro/{membroId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorMembro(int membroId)
    {
        var resultado = await _fidelidadeService.ObterPorMembroAsync(membroId);
        return resultado.Sucesso ? Ok(resultado.Dados) : NotFound(resultado.Erro);
    }

    /// <summary>
    /// Obtém todas as recompensas disponíveis
    /// </summary>
    [HttpGet("recompensas")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterRecompensas()
    {
        var resultado = await _fidelidadeService.ObterRecompensasDisponiveisAsync();
        return resultado.Sucesso ? Ok(resultado.Dados) : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Resgata uma recompensa
    /// </summary>
    [HttpPost("resgatar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResgatarRecompensa([FromBody] ResgatarRecompensaRequest request)
    {
        var resultado = await _fidelidadeService.ResgatarRecompensaAsync(request);
        return resultado.Sucesso ? Ok() : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Aprova um resgate
    /// </summary>
    [HttpPost("resgates/{resgateId}/aprovar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AprovarResgate(int resgateId)
    {
        var resultado = await _fidelidadeService.AprovarResgateAsync(resgateId);
        return resultado.Sucesso ? Ok() : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Cancela um resgate
    /// </summary>
    [HttpPost("resgates/{resgateId}/cancelar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CancelarResgate(int resgateId)
    {
        var resultado = await _fidelidadeService.CancelarResgateAsync(resgateId);
        return resultado.Sucesso ? Ok() : BadRequest(resultado.Erro);
    }
}
