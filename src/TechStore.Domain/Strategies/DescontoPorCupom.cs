using TechStore.Domain.Enums;
using TechStore.Domain.Exceptions;
using TechStore.Domain.Interfaces;
using TechStore.Domain.ValueObjects;

namespace TechStore.Domain.Strategies;

public sealed class DescontoPorCupom : IEstrategiaDeDesconto
{
    private static readonly IReadOnlyDictionary<string, decimal> CuponsValidos =
        new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
        {
            ["TECH10"] = 0.10m,
            ["CLOUD15"] = 0.15m,
            ["TECH20"] = 0.20m
        };

    public TipoDeDesconto Tipo => TipoDeDesconto.Cupom;

    public decimal Calcular(ContextoDeDesconto contexto)
    {
        var codigo = contexto.CodigoCupom?.Trim() ?? string.Empty;

        if (!CuponsValidos.TryGetValue(codigo, out var percentual))
        {
            throw new ExcecaoDeDominio("Cupom promocional inválido ou não informado.");
        }

        return Math.Round(contexto.ValorBruto * percentual, 2);
    }
}
