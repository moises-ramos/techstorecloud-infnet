using TechStore.Application.Interfaces;
using TechStore.Domain.Entities;
using TechStore.Domain.Exceptions;
using TechStore.Domain.Interfaces;
using TechStore.Domain.ValueObjects;

namespace TechStore.Application.Services;

public sealed class GestorDeEstoqueDeVenda : IGestorDeEstoqueDeVenda
{
    private readonly IRepositorioDeProduto _repositorio;
    private readonly IPublicadorDeEstoqueBaixo _publicador;

    public GestorDeEstoqueDeVenda(
        IRepositorioDeProduto repositorio,
        IPublicadorDeEstoqueBaixo publicador)
    {
        _repositorio = repositorio;
        _publicador = publicador;
    }

    public async Task<Produto> ObterProdutoAtivoAsync(int produtoId)
    {
        var produto = await _repositorio.ConsultarPorIdAsync(produtoId);

        if (produto is null)
        {
            throw new ExcecaoDeRecursoNaoEncontrado($"Produto com Id {produtoId} não encontrado.");
        }

        return produto;
    }

    public async Task ConfirmarBaixaAsync(Produto produto)
    {
        await _repositorio.AtualizarAsync(produto);

        if (!produto.EstaComEstoqueCritico())
        {
            return;
        }

        var evento = new EventoDeEstoqueBaixo
        {
            ProdutoId = produto.Id,
            NomeProduto = produto.Nome,
            QuantidadeAtual = produto.QuantidadeEstoque
        };

        await _publicador.PublicarAsync(evento);
    }
}
