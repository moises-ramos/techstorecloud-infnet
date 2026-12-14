using TechStore.Domain.Entities;
using TechStore.Domain.Exceptions;
using TechStore.Domain.ValueObjects;

namespace TechStore.UnitTests.Domain;

public sealed class ProdutoTests
{
    [Fact]
    public void Criar_ComDadosValidos_DeveCriarProdutoAtivo()
    {
        var produto = Produto.Criar(CriarDadosValidos(25));

        Assert.Equal("Licença Microsoft 365", produto.Nome);
        Assert.Equal("Software", produto.Categoria);
        Assert.Equal(25, produto.QuantidadeEstoque);
        Assert.True(produto.Ativo);
        Assert.False(produto.EstaComEstoqueCritico());
    }

    [Fact]
    public void Criar_ComPrecoInvalido_DeveLancarExcecaoDeDominio()
    {
        var dados = new DadosDoProduto
        {
            Nome = "Teclado Mecânico",
            Categoria = "Hardware",
            Preco = 0m,
            QuantidadeEstoque = 5
        };

        Assert.Throws<ExcecaoDeDominio>(() => Produto.Criar(dados));
    }

    [Fact]
    public void DebitarEstoque_QuandoAtingeLimiteCritico_DeveMarcarComoCritico()
    {
        var produto = Produto.Criar(CriarDadosValidos(12));

        produto.DebitarEstoque(2);

        Assert.Equal(10, produto.QuantidadeEstoque);
        Assert.True(produto.EstaComEstoqueCritico());
    }

    [Fact]
    public void DebitarEstoque_ComQuantidadeMaiorQueSaldo_DeveLancarExcecaoDeDominio()
    {
        var produto = Produto.Criar(CriarDadosValidos(3));

        Assert.Throws<ExcecaoDeDominio>(() => produto.DebitarEstoque(5));
    }

    [Fact]
    public void Desativar_DeveInativarEImpedirNovaAtualizacao()
    {
        var produto = Produto.Criar(CriarDadosValidos(15));

        produto.Desativar();

        Assert.False(produto.Ativo);
        Assert.Throws<ExcecaoDeDominio>(() => produto.Atualizar(CriarDadosValidos(20)));
    }

    private static DadosDoProduto CriarDadosValidos(int estoque)
    {
        return new DadosDoProduto
        {
            Nome = "Licença Microsoft 365",
            Descricao = "Assinatura anual corporativa",
            Categoria = "Software",
            Preco = 500m,
            QuantidadeEstoque = estoque
        };
    }
}
