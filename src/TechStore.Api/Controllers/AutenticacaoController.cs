using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;

namespace TechStore.Api.Controllers;

[ApiController]
[Route("api/autenticacao")]
public sealed class AutenticacaoController : ControllerBase
{
    private readonly IServicoDeAutenticacao _servicoDeAutenticacao;

    public AutenticacaoController(IServicoDeAutenticacao servicoDeAutenticacao)
    {
        _servicoDeAutenticacao = servicoDeAutenticacao;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Entrar([FromBody] LoginEntradaDto entrada)
    {
        var resposta = _servicoDeAutenticacao.Autenticar(entrada);
        return Ok(resposta);
    }
}
