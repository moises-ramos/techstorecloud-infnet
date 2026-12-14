namespace TechStore.Domain.ValueObjects;

public sealed class ContextoDeDesconto
{
    public string Categoria { get; init; } = string.Empty;

    public decimal ValorBruto { get; init; }

    public string? CodigoCupom { get; init; }
}
