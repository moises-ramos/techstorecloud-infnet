using TechStore.Domain.Enums;

namespace TechStore.Domain.ValueObjects;

public sealed class DadosDaVenda
{
    public int ProdutoId { get; init; }

    public string NomeProduto { get; init; } = string.Empty;

    public int Quantidade { get; init; }

    public decimal PrecoUnitario { get; init; }

    public decimal ValorDesconto { get; init; }

    public TipoDeDesconto TipoDeDesconto { get; init; }

    public string? CodigoCupom { get; init; }
}
