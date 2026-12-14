using TechStore.Domain.Entities;
using TechStore.Domain.Interfaces;
using TechStore.Domain.ValueObjects;

namespace TechStore.Application.Observers;

public sealed class ObservadorDeAlertaEmBanco : IObservadorDeEstoqueBaixo
{
    private readonly IRepositorioDeAlertaDeEstoque _repositorio;

    public ObservadorDeAlertaEmBanco(IRepositorioDeAlertaDeEstoque repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task NotificarAsync(EventoDeEstoqueBaixo evento)
    {
        var alerta = AlertaDeEstoque.Criar(evento);
        await _repositorio.AdicionarAsync(alerta);
    }
}
