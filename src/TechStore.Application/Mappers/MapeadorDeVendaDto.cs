using TechStore.Application.DTOs;
using TechStore.Domain.Entities;

namespace TechStore.Application.Mappers;

public static class MapeadorDeVendaDto
{
    public static VendaRespostaDto ParaResposta(Venda venda)
    {
        return new VendaRespostaDto
        {
            Id = venda.Id,
            ProdutoId = venda.ProdutoId,
            NomeProduto = venda.NomeProduto,
            Quantidade = venda.Quantidade,
            PrecoUnitario = venda.PrecoUnitario,
            ValorBruto = venda.ValorBruto,
            ValorDesconto = venda.ValorDesconto,
            ValorFinal = venda.ValorFinal,
            TipoDeDesconto = venda.TipoDeDesconto,
            CodigoCupom = venda.CodigoCupom,
            DataVenda = venda.DataVenda
        };
    }
}
