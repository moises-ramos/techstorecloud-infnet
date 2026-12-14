using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;
using TechStore.Application.Mappers;
using TechStore.Domain.Interfaces;

namespace TechStore.Application.Services;

public sealed class ServicoDeAlertaDeEstoque : IServicoDeAlertaDeEstoque
{
    private readonly IRepositorioDeAlertaDeEstoque _repositorio;

    public ServicoDeAlertaDeEstoque(IRepositorioDeAlertaDeEstoque repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IEnumerable<AlertaDeEstoqueDto>> ConsultarTodosAsync()
    {
        var alertas = await _repositorio.ConsultarTodosAsync();
        return alertas.Select(MapeadorDeAlertaDto.ParaResposta);
    }
}
