using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaGestaoMembros.Application.DTOs.Membro;
using SistemaGestaoMembros.Application.Interfaces;
using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.API.Controllers;

/// <summary>
/// Controller para gerenciamento de membros
/// </summary>
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MembrosController : ControllerBase
{
    private readonly IMembroService _membroService;

    public MembrosController(IMembroService membroService)
    {
        _membroService = membroService ?? throw new ArgumentNullException(nameof(membroService));
    }

    /// <summary>
    /// Obtém todos os membros
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterTodos()
    {
        var resultado = await _membroService.ObterTodosAsync();
        return resultado.Sucesso ? Ok(resultado.Dados) : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Obtém um membro por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var resultado = await _membroService.ObterPorIdAsync(id);
        return resultado.Sucesso ? Ok(resultado.Dados) : NotFound(resultado.Erro);
    }

    /// <summary>
    /// Busca membros por nome
    /// </summary>
    [HttpGet("buscar/{nome}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> BuscarPorNome(string nome)
    {
        var resultado = await _membroService.BuscarPorNomeAsync(nome);
        return resultado.Sucesso ? Ok(resultado.Dados) : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Obtém membros por status
    /// </summary>
    [HttpGet("status/{status}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterPorStatus(StatusMembro status)
    {
        var resultado = await _membroService.ObterPorStatusAsync(status);
        return resultado.Sucesso ? Ok(resultado.Dados) : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Cria um novo membro
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Manager,Admin")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Criar([FromBody] CriarMembroRequest request)
    {
        var resultado = await _membroService.CriarAsync(request);

        if (!resultado.Sucesso)
            return BadRequest(resultado.Erro);

        return CreatedAtAction(nameof(ObterPorId), new { id = resultado.Dados!.Id }, resultado.Dados);
    }

    /// <summary>
    /// Atualiza um membro existente
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Manager,Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarMembroRequest request)
    {
        if (id != request.Id)
            return BadRequest("ID do membro não corresponde");

        var resultado = await _membroService.AtualizarAsync(request);
        return resultado.Sucesso ? Ok(resultado.Dados) : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Altera o status de um membro
    /// </summary>
    [HttpPatch("{id}/status")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AlterarStatus(int id, [FromBody] StatusMembro novoStatus)
    {
        var resultado = await _membroService.AlterarStatusAsync(id, novoStatus);
        return resultado.Sucesso ? Ok() : BadRequest(resultado.Erro);
    }

    /// <summary>
    /// Remove um membro (apenas Admin)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Remover(int id)
    {
        var resultado = await _membroService.RemoverAsync(id);
        return resultado.Sucesso ? NoContent() : BadRequest(resultado.Erro);
    }
}
