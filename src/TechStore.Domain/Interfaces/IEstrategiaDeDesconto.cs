using TechStore.Domain.Enums;
using TechStore.Domain.ValueObjects;

namespace TechStore.Domain.Interfaces;

public interface IEstrategiaDeDesconto
{
    TipoDeDesconto Tipo { get; }

    decimal Calcular(ContextoDeDesconto contexto);
}
