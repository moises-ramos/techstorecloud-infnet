using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;

namespace TechStore.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/alertas")]
public sealed class AlertasController : ControllerBase
{
    private readonly IServicoDeAlertaDeEstoque _servicoDeAlerta;

    public AlertasController(IServicoDeAlertaDeEstoque servicoDeAlerta)
    {
        _servicoDeAlerta = servicoDeAlerta;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AlertaDeEstoqueDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> ConsultarTodos()
    {
        var alertas = await _servicoDeAlerta.ConsultarTodosAsync();
        return Ok(alertas);
    }
}
