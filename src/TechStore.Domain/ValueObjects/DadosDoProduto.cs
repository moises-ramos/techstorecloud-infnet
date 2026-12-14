namespace TechStore.Domain.ValueObjects;

public sealed class DadosDoProduto
{
    public string Nome { get; init; } = string.Empty;

    public string Descricao { get; init; } = string.Empty;

    public string Categoria { get; init; } = string.Empty;

    public decimal Preco { get; init; }

    public int QuantidadeEstoque { get; init; }
}
