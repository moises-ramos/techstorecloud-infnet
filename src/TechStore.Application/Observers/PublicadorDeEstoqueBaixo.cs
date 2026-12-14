using TechStore.Domain.Interfaces;
using TechStore.Domain.ValueObjects;

namespace TechStore.Application.Observers;

public sealed class PublicadorDeEstoqueBaixo : IPublicadorDeEstoqueBaixo
{
    private readonly IEnumerable<IObservadorDeEstoqueBaixo> _observadores;

    public PublicadorDeEstoqueBaixo(IEnumerable<IObservadorDeEstoqueBaixo> observadores)
    {
        _observadores = observadores;
    }

    public async Task PublicarAsync(EventoDeEstoqueBaixo evento)
    {
        foreach (var observador in _observadores)
        {
            await observador.NotificarAsync(evento);
        }
    }
}
