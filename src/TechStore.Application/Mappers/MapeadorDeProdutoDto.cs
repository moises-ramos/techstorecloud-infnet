using TechStore.Application.DTOs;
using TechStore.Domain.Entities;
using TechStore.Domain.ValueObjects;

namespace TechStore.Application.Mappers;

public static class MapeadorDeProdutoDto
{
    public static DadosDoProduto ParaDominio(ProdutoEntradaDto entrada)
    {
        return new DadosDoProduto
        {
            Nome = entrada.Nome,
            Descricao = entrada.Descricao,
            Categoria = entrada.Categoria,
            Preco = entrada.Preco,
            QuantidadeEstoque = entrada.QuantidadeEstoque
        };
    }

    public static ProdutoRespostaDto ParaResposta(Produto produto)
    {
        return new ProdutoRespostaDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Categoria = produto.Categoria,
            Preco = produto.Preco,
            QuantidadeEstoque = produto.QuantidadeEstoque,
            EstoqueCritico = produto.EstaComEstoqueCritico(),
            DataCriacao = produto.DataCriacao,
            DataAtualizacao = produto.DataAtualizacao,
            Ativo = produto.Ativo
        };
    }
}
