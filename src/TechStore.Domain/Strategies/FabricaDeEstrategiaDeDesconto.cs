using TechStore.Domain.Enums;
using TechStore.Domain.Exceptions;
using TechStore.Domain.Interfaces;

namespace TechStore.Domain.Strategies;

public sealed class FabricaDeEstrategiaDeDesconto : IFabricaDeEstrategiaDeDesconto
{
    private readonly IReadOnlyDictionary<TipoDeDesconto, IEstrategiaDeDesconto> _estrategias;

    public FabricaDeEstrategiaDeDesconto(IEnumerable<IEstrategiaDeDesconto> estrategias)
    {
        _estrategias = estrategias.ToDictionary(estrategia => estrategia.Tipo);
    }

    public IEstrategiaDeDesconto Criar(TipoDeDesconto tipo)
    {
        if (!_estrategias.TryGetValue(tipo, out var estrategia))
        {
            throw new ExcecaoDeDominio($"Tipo de desconto não suportado: {tipo}.");
        }

        return estrategia;
    }
}
