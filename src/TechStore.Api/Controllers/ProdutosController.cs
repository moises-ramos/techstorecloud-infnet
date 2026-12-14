using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;

namespace TechStore.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/produtos")]
public sealed class ProdutosController : ControllerBase
{
    private readonly IServicoDeProduto _servicoDeProduto;

    public ProdutosController(IServicoDeProduto servicoDeProduto)
    {
        _servicoDeProduto = servicoDeProduto;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProdutoRespostaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ConsultarTodos()
    {
        var produtos = await _servicoDeProduto.ConsultarTodosAsync();
        return Ok(produtos);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProdutoRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConsultarPorId(int id)
    {
        var produto = await _servicoDeProduto.ConsultarPorIdAsync(id);
        return Ok(produto);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ProdutoRespostaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] ProdutoEntradaDto entrada)
    {
        var produto = await _servicoDeProduto.CriarAsync(entrada);
        return CreatedAtAction(nameof(ConsultarPorId), new { id = produto.Id }, produto);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProdutoRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Atualizar(int id, [FromBody] ProdutoEntradaDto entrada)
    {
        var produto = await _servicoDeProduto.AtualizarAsync(id, entrada);
        return Ok(produto);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        await _servicoDeProduto.RemoverAsync(id);
        return NoContent();
    }
}
