namespace TechStore.Domain.ValueObjects;

public sealed class EventoDeEstoqueBaixo
{
    public int ProdutoId { get; init; }

    public string NomeProduto { get; init; } = string.Empty;

    public int QuantidadeAtual { get; init; }

    public DateTime OcorridoEm { get; init; } = DateTime.UtcNow;
}
