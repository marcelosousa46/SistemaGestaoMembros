using Microsoft.AspNetCore.Mvc;
using SistemaGestaoMembros.Application.DTOs.Recibo;
using SistemaGestaoMembros.Application.Interfaces;

namespace SistemaGestaoMembros.API.Controllers;

/// <summary>
/// Controller para gerenciamento de recibos
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class RecibosController : ControllerBase
{
    private readonly IReciboService _reciboService;

    public RecibosController(IReciboService reciboService)
    {
        _reciboService = reciboService ?? throw new ArgumentNullException(nameof(reciboService));
    }

    /// <summary>
    /// Obtém um recibo por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var resultado = await _reciboService.ObterPorIdAsync(id);
        return resultado.Sucesso ? Ok(resultado.Dados) : NotFound(resultado.Erro);
    }

    /// <summary>
    /// Obtém um recibo por número
    /// </summary>
    [HttpGet("numero/{numero}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorNumero(string numero)
    {
        var resultado = await _reciboService.ObterPorNumeroAsync(numero);
        return resultado.Sucesso ? Ok(resultado.Dados) : NotFound(resultado.Erro);
    }

    /// <summary>
    /// Obtém recibos de um membro
    /// </summary>
    [HttpGet("membro/{membroId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorMembro(int membroId)
    {
        var resultado = await _reciboService.ObterPorMembroAsync(membroId);
        return resultado.Sucesso ? Ok(resultado.Dados) : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Cria um novo recibo
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarReciboRequest request)
    {
        var resultado = await _reciboService.CriarAsync(request);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Dados!.Id }, resultado.Dados);
    }

    /// <summary>
    /// Cancela um recibo
    /// </summary>
    [HttpPost("{id}/cancelar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cancelar(int id)
    {
        var resultado = await _reciboService.CancelarAsync(id);
        return resultado.Sucesso ? Ok() : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Estorna um recibo
    /// </summary>
    [HttpPost("{id}/estornar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Estornar(int id)
    {
        var resultado = await _reciboService.EstornarAsync(id);
        return resultado.Sucesso ? Ok() : BadRequest(resultado.Erro);
    }
}
