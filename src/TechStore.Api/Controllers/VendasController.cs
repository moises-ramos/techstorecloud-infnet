using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;

namespace TechStore.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/vendas")]
public sealed class VendasController : ControllerBase
{
    private readonly IServicoDeVenda _servicoDeVenda;

    public VendasController(IServicoDeVenda servicoDeVenda)
    {
        _servicoDeVenda = servicoDeVenda;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<VendaRespostaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ConsultarTodas()
    {
        var vendas = await _servicoDeVenda.ConsultarTodasAsync();
        return Ok(vendas);
    }

    [HttpPost]
    [ProducesResponseType(typeof(VendaRespostaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Registrar([FromBody] VendaEntradaDto entrada)
    {
        var venda = await _servicoDeVenda.RegistrarAsync(entrada);
        return Created($"/api/vendas/{venda.Id}", venda);
    }
}
