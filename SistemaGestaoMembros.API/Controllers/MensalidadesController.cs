using Microsoft.AspNetCore.Mvc;
using SistemaGestaoMembros.Application.DTOs.Mensalidade;
using SistemaGestaoMembros.Application.Interfaces;

namespace SistemaGestaoMembros.API.Controllers;

/// <summary>
/// Controller para gerenciamento de mensalidades
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MensalidadesController : ControllerBase
{
    private readonly IMensalidadeService _mensalidadeService;

    public MensalidadesController(IMensalidadeService mensalidadeService)
    {
        _mensalidadeService = mensalidadeService ?? throw new ArgumentNullException(nameof(mensalidadeService));
    }

    /// <summary>
    /// Obtém uma mensalidade por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var resultado = await _mensalidadeService.ObterPorIdAsync(id);
        return resultado.Sucesso ? Ok(resultado.Dados) : NotFound(resultado.Erro);
    }

    /// <summary>
    /// Obtém mensalidades de um membro
    /// </summary>
    [HttpGet("membro/{membroId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorMembro(int membroId)
    {
        var resultado = await _mensalidadeService.ObterPorMembroAsync(membroId);
        return resultado.Sucesso ? Ok(resultado.Dados) : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Obtém todas as mensalidades
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterTodas()
    {
        var resultado = await _mensalidadeService.ObterTodasAsync();
        return resultado.Sucesso ? Ok(resultado.Dados) : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Obtém mensalidades vencidas
    /// </summary>
    [HttpGet("vencidas")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterVencidas()
    {
        var resultado = await _mensalidadeService.ObterVencidasAsync();
        return resultado.Sucesso ? Ok(resultado.Dados) : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Cria uma nova mensalidade
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarMensalidadeRequest request)
    {
        var resultado = await _mensalidadeService.CriarAsync(request);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Dados!.Id }, resultado.Dados);
    }

    /// <summary>
    /// Registra o pagamento de uma mensalidade
    /// </summary>
    [HttpPost("pagar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Pagar([FromBody] PagarMensalidadeRequest request)
    {
        var resultado = await _mensalidadeService.PagarAsync(request);
        return resultado.Sucesso ? Ok(resultado.Dados) : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Cancela uma mensalidade
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Cancelar(int id)
    {
        var resultado = await _mensalidadeService.CancelarAsync(id);
        return resultado.Sucesso ? NoContent() : BadRequest(resultado.Erro);
    }
}
