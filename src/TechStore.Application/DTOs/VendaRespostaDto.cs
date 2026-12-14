using TechStore.Domain.Enums;

namespace TechStore.Application.DTOs;

public class VendaRespostaDto
{
    public int Id { get; set; }

    public int ProdutoId { get; set; }

    public string NomeProduto { get; set; } = string.Empty;

    public int Quantidade { get; set; }

    public decimal PrecoUnitario { get; set; }

    public decimal ValorBruto { get; set; }

    public decimal ValorDesconto { get; set; }

    public decimal ValorFinal { get; set; }

    public TipoDeDesconto TipoDeDesconto { get; set; }

    public string? CodigoCupom { get; set; }

    public DateTime DataVenda { get; set; }
}
