using TechStore.Domain.Enums;
using TechStore.Domain.Interfaces;
using TechStore.Domain.ValueObjects;

namespace TechStore.Domain.Strategies;

public sealed class DescontoPadrao : IEstrategiaDeDesconto
{
    public TipoDeDesconto Tipo => TipoDeDesconto.Nenhum;

    public decimal Calcular(ContextoDeDesconto contexto)
    {
        return 0m;
    }
}
