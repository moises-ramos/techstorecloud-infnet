using TechStore.Domain.ValueObjects;

namespace TechStore.Domain.Interfaces;

public interface IObservadorDeEstoqueBaixo
{
    Task NotificarAsync(EventoDeEstoqueBaixo evento);
}
