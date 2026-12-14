using System.ComponentModel.DataAnnotations;
using TechStore.Domain.Enums;

namespace TechStore.Application.DTOs;

public class VendaEntradaDto
{
    [Range(1, int.MaxValue, ErrorMessage = "O produto informado é inválido.")]
    public int ProdutoId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A quantidade vendida deve ser maior que zero.")]
    public int Quantidade { get; set; }

    public TipoDeDesconto TipoDeDesconto { get; set; } = TipoDeDesconto.Nenhum;

    [StringLength(50, ErrorMessage = "O código do cupom deve ter no máximo 50 caracteres.")]
    public string? CodigoCupom { get; set; }
}
