using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using TechStore.Domain.Exceptions;

namespace TechStore.Api.Middleware;

public sealed class MiddlewareDeExcecoes
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<MiddlewareDeExcecoes> _registrador;

    public MiddlewareDeExcecoes(RequestDelegate proximo, ILogger<MiddlewareDeExcecoes> registrador)
    {
        _proximo = proximo;
        _registrador = registrador;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await _proximo(contexto);
        }
        catch (Exception excecao)
        {
            await TratarExcecaoAsync(contexto, excecao);
        }
    }

    private async Task TratarExcecaoAsync(HttpContext contexto, Exception excecao)
    {
        var codigoStatus = MapearCodigoStatus(excecao);
        RegistrarErroSeInterno(codigoStatus, excecao);

        var problema = CriarDetalhesDoProblema(codigoStatus, excecao);
        contexto.Response.StatusCode = codigoStatus;
        contexto.Response.ContentType = "application/problem+json";

        await contexto.Response.WriteAsync(JsonSerializer.Serialize(problema));
    }

    private static int MapearCodigoStatus(Exception excecao)
    {
        return excecao switch
        {
            ExcecaoDeDominio => StatusCodes.Status400BadRequest,
            ExcecaoDeRecursoNaoEncontrado => StatusCodes.Status404NotFound,
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            _ => StatusCodes.Status500InternalServerError
        };
    }

    private void RegistrarErroSeInterno(int codigoStatus, Exception excecao)
    {
        if (codigoStatus != StatusCodes.Status500InternalServerError)
        {
            return;
        }

        _registrador.LogError(excecao, "Erro interno não tratado na API TechStore.");
    }

    private static ProblemDetails CriarDetalhesDoProblema(int codigoStatus, Exception excecao)
    {
        var detalhe = codigoStatus == StatusCodes.Status500InternalServerError
            ? "Ocorreu um erro interno inesperado."
            : excecao.Message;

        return new ProblemDetails
        {
            Status = codigoStatus,
            Title = "Falha ao processar a requisição",
            Detail = detalhe
        };
    }
}
