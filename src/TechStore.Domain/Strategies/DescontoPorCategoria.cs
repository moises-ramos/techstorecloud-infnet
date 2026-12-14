using TechStore.Domain.Enums;
using TechStore.Domain.Interfaces;
using TechStore.Domain.ValueObjects;

namespace TechStore.Domain.Strategies;

public sealed class DescontoPorCategoria : IEstrategiaDeDesconto
{
    private const decimal PercentualPadrao = 0.05m;

    private static readonly IReadOnlyDictionary<string, decimal> PercentuaisPorCategoria =
        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            ["Cloud"] = 0.15m,
            ["Software"] = 0.10m,
            ["Licenças"] = 0.10m,
            ["Serviços"] = 0.08m
        };

    public TipoDeDesconto Tipo => TipoDeDesconto.Categoria;

    public decimal Calcular(ContextoDeDesconto contexto)
    {
        var percentual = PercentuaisPorCategoria.GetValueOrDefault(contexto.Categoria, PercentualPadrao);
        return Math.Round(contexto.ValorBruto * percentual, 2);
    }
}
