using TechStore.Application.DTOs;
using TechStore.Application.Services;
using TechStore.Domain.Exceptions;
using TechStore.UnitTests.Doubles;

namespace TechStore.UnitTests.Application;

public sealed class ServicoDeProdutoTests
{
    [Fact]
    public async Task CriarEAtualizar_DevePersistirAlteracoesNoCatalogo()
    {
        var repositorio = new RepositorioDeProdutoEmMemoria();
        var servico = new ServicoDeProduto(repositorio);

        var criado = await servico.CriarAsync(CriarEntrada("Mouse Sem Fio", 20));
        var atualizado = await servico.AtualizarAsync(criado.Id, CriarEntrada("Mouse Ergonômico", 8));

        Assert.Equal("Mouse Ergonômico", atualizado.Nome);
        Assert.Equal(8, atualizado.QuantidadeEstoque);
        Assert.True(atualizado.EstoqueCritico);
    }

    [Fact]
    public async Task RemoverAsync_DeveDesativarEImpedirConsultaPosterior()
    {
        var repositorio = new RepositorioDeProdutoEmMemoria();
        var servico = new ServicoDeProduto(repositorio);
        var criado = await servico.CriarAsync(CriarEntrada("Headset USB", 15));

        await servico.RemoverAsync(criado.Id);

        await Assert.ThrowsAsync<ExcecaoDeRecursoNaoEncontrado>(() => servico.ConsultarPorIdAsync(criado.Id));
    }

    private static ProdutoEntradaDto CriarEntrada(string nome, int estoque)
    {
        return new ProdutoEntradaDto
        {
            Nome = nome,
            Descricao = "Periférico corporativo",
            Categoria = "Acessórios",
            Preco = 199.90m,
            QuantidadeEstoque = estoque
        };
    }
}
