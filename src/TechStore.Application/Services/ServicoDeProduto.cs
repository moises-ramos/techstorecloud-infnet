using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;
using TechStore.Application.Mappers;
using TechStore.Domain.Entities;
using TechStore.Domain.Exceptions;
using TechStore.Domain.Interfaces;

namespace TechStore.Application.Services;

public sealed class ServicoDeProduto : IServicoDeProduto
{
    private readonly IRepositorioDeProduto _repositorio;

    public ServicoDeProduto(IRepositorioDeProduto repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<IEnumerable<ProdutoRespostaDto>> ConsultarTodosAsync()
    {
        var produtos = await _repositorio.ConsultarTodosAsync();
        return produtos.Select(MapeadorDeProdutoDto.ParaResposta);
    }

    public async Task<ProdutoRespostaDto> ConsultarPorIdAsync(int id)
    {
        var produto = await ObterProdutoOuFalharAsync(id);
        return MapeadorDeProdutoDto.ParaResposta(produto);
    }

    public async Task<ProdutoRespostaDto> CriarAsync(ProdutoEntradaDto entrada)
    {
        var dados = MapeadorDeProdutoDto.ParaDominio(entrada);
        var produto = Produto.Criar(dados);
        var produtoSalvo = await _repositorio.AdicionarAsync(produto);

        return MapeadorDeProdutoDto.ParaResposta(produtoSalvo);
    }

    public async Task<ProdutoRespostaDto> AtualizarAsync(int id, ProdutoEntradaDto entrada)
    {
        var produto = await ObterProdutoOuFalharAsync(id);
        var dados = MapeadorDeProdutoDto.ParaDominio(entrada);

        produto.Atualizar(dados);
        await _repositorio.AtualizarAsync(produto);

        return MapeadorDeProdutoDto.ParaResposta(produto);
    }

    public async Task RemoverAsync(int id)
    {
        var produto = await ObterProdutoOuFalharAsync(id);

        produto.Desativar();
        await _repositorio.AtualizarAsync(produto);
    }

    private async Task<Produto> ObterProdutoOuFalharAsync(int id)
    {
        var produto = await _repositorio.ConsultarPorIdAsync(id);

        if (produto is null)
        {
            throw new ExcecaoDeRecursoNaoEncontrado($"Produto com Id {id} não encontrado.");
        }

        return produto;
    }
}
