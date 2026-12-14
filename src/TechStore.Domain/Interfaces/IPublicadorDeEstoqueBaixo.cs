using TechStore.Domain.ValueObjects;

namespace TechStore.Domain.Interfaces;

public interface IPublicadorDeEstoqueBaixo
{
    Task PublicarAsync(EventoDeEstoqueBaixo evento);
}
