using System.ComponentModel.DataAnnotations;
using TechStore.Domain.Entities;

namespace TechStore.Application.DTOs;

public class ProdutoEntradaDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(Produto.TamanhoMaximoNome, MinimumLength = Produto.TamanhoMinimoNome, ErrorMessage = "O nome deve ter entre 2 e 200 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(Produto.TamanhoMaximoDescricao, ErrorMessage = "A descrição deve ter no máximo 1000 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Required(ErrorMessage = "A categoria é obrigatória.")]
    [StringLength(Produto.TamanhoMaximoCategoria, ErrorMessage = "A categoria deve ter no máximo 100 caracteres.")]
    public string Categoria { get; set; } = string.Empty;

    [Required(ErrorMessage = "O preço é obrigatório.")]
    [Range(0.01, 999999.99, ErrorMessage = "O preço deve estar entre R$ 0,01 e R$ 999.999,99.")]
    public decimal Preco { get; set; }

    [Required(ErrorMessage = "A quantidade em estoque é obrigatória.")]
    [Range(0, int.MaxValue, ErrorMessage = "A quantidade em estoque não pode ser negativa.")]
    public int QuantidadeEstoque { get; set; }
}
