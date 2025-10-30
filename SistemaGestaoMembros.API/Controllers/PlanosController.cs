using Microsoft.AspNetCore.Mvc;
using SistemaGestaoMembros.Application.DTOs.Plano;
using SistemaGestaoMembros.Application.Interfaces;

namespace SistemaGestaoMembros.API.Controllers;

/// <summary>
/// Controller para gerenciamento de planos
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PlanosController : ControllerBase
{
    private readonly IPlanoService _planoService;

    public PlanosController(IPlanoService planoService)
    {
        _planoService = planoService;
    }

    /// <summary>
    /// Obtém todos os planos cadastrados
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ObterTodos()
    {
        var result = await _planoService.ObterTodosAsync();

        if (!result.Sucesso)
            return BadRequest(result.Erro);

        return Ok(result.Dados);
    }

    /// <summary>
    /// Obtém apenas os planos ativos
    /// </summary>
    [HttpGet("ativos")]
    public async Task<IActionResult> ObterAtivos()
    {
        var result = await _planoService.ObterAtivosAsync();

        if (!result.Sucesso)
            return BadRequest(result.Erro);

        return Ok(result.Dados);
    }

    /// <summary>
    /// Obtém um plano por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var result = await _planoService.ObterPorIdAsync(id);

        if (!result.Sucesso)
            return NotFound(result.Erro);

        return Ok(result.Dados);
    }

    /// <summary>
    /// Cria um novo plano
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> Criar([FromBody] CriarPlanoRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _planoService.CriarAsync(request);

        if (!result.Sucesso)
            return BadRequest(result.Erro);

        return CreatedAtAction(nameof(ObterPorId), new { id = result.Dados!.Id }, result.Dados);
    }

    /// <summary>
    /// Atualiza um plano existente
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, [FromBody] AtualizarPlanoRequest request)
    {
        if (id != request.Id)
            return BadRequest("ID da URL não corresponde ao ID do corpo da requisição");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _planoService.AtualizarAsync(request);

        if (!result.Sucesso)
            return BadRequest(result.Erro);

        return Ok(result.Dados);
    }

    /// <summary>
    /// Ativa um plano
    /// </summary>
    [HttpPatch("{id}/ativar")]
    public async Task<IActionResult> Ativar(int id)
    {
        var result = await _planoService.AtivarAsync(id);

        if (!result.Sucesso)
            return BadRequest(result.Erro);

        return NoContent();
    }

    /// <summary>
    /// Desativa um plano
    /// </summary>
    [HttpPatch("{id}/desativar")]
    public async Task<IActionResult> Desativar(int id)
    {
        var result = await _planoService.DesativarAsync(id);

        if (!result.Sucesso)
            return BadRequest(result.Erro);

        return NoContent();
    }

    /// <summary>
    /// Exclui um plano (se não houver dependências)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var result = await _planoService.ExcluirAsync(id);

        if (!result.Sucesso)
            return BadRequest(result.Erro);

        return NoContent();
    }
}
