using TechStore.Application.DTOs;
using TechStore.Application.Observers;
using TechStore.Application.Services;
using TechStore.Domain.Entities;
using TechStore.Domain.Enums;
using TechStore.Domain.Exceptions;
using TechStore.Domain.Interfaces;
using TechStore.Domain.Strategies;
using TechStore.Domain.ValueObjects;
using TechStore.UnitTests.Doubles;

namespace TechStore.UnitTests.Application;

public sealed class ServicoDeVendaEObserverTests
{
    [Fact]
    public async Task RegistrarAsync_QuandoEstoqueFicaCritico_DevePersistirAlertaEEnviarPush()
    {
        var ambiente = await CriarAmbienteComProdutoAsync(12);
        var entrada = new VendaEntradaDto
        {
            ProdutoId = ambiente.ProdutoId,
            Quantidade = 4,
            TipoDeDesconto = TipoDeDesconto.Categoria
        };

        var venda = await ambiente.Servico.RegistrarAsync(entrada);

        Assert.Equal(2000m, venda.ValorBruto);
        Assert.Equal(200m, venda.ValorDesconto);
        Assert.Equal(1800m, venda.ValorFinal);
        Assert.Single(ambiente.Alertas.Alertas);
        Assert.Single(ambiente.Push.MensagensEnviadas);
    }

    [Fact]
    public async Task RegistrarAsync_QuandoEstoquePermaneceAcimaDoLimite_NaoDeveDispararAlerta()
    {
        var ambiente = await CriarAmbienteComProdutoAsync(30);
        var entrada = new VendaEntradaDto
        {
            ProdutoId = ambiente.ProdutoId,
            Quantidade = 5,
            TipoDeDesconto = TipoDeDesconto.Nenhum
        };

        await ambiente.Servico.RegistrarAsync(entrada);

        Assert.Empty(ambiente.Alertas.Alertas);
        Assert.Empty(ambiente.Push.MensagensEnviadas);
    }

    [Fact]
    public async Task RegistrarAsync_ComCupomInvalido_DeveFalharSemRegistrarVendaOuAlerta()
    {
        var ambiente = await CriarAmbienteComProdutoAsync(12);
        var entrada = new VendaEntradaDto
        {
            ProdutoId = ambiente.ProdutoId,
            Quantidade = 5,
            TipoDeDesconto = TipoDeDesconto.Cupom,
            CodigoCupom = "CUPOM_ERRADO"
        };

        await Assert.ThrowsAsync<ExcecaoDeDominio>(() => ambiente.Servico.RegistrarAsync(entrada));

        Assert.Empty(ambiente.Vendas.Vendas);
        Assert.Empty(ambiente.Alertas.Alertas);
        Assert.Empty(ambiente.Push.MensagensEnviadas);
    }

    private static async Task<AmbienteDeVenda> CriarAmbienteComProdutoAsync(int estoqueInicial)
    {
        var produtos = new RepositorioDeProdutoEmMemoria();
        var vendas = new RepositorioDeVendaEmMemoria();
        var alertas = new RepositorioDeAlertaEmMemoria();
        var push = new NotificadorPushEspiao();

        var produto = await produtos.AdicionarAsync(Produto.Criar(new DadosDoProduto
        {
            Nome = "Licença Visual Studio",
            Descricao = "Licença corporativa",
            Categoria = "Software",
            Preco = 500m,
            QuantidadeEstoque = estoqueInicial
        }));

        IEstrategiaDeDesconto[] estrategias = [new DescontoPadrao(), new DescontoPorCategoria(), new DescontoPorCupom()];
        var fabrica = new FabricaDeEstrategiaDeDesconto(estrategias);
        IObservadorDeEstoqueBaixo[] observadores = [new ObservadorDeAlertaEmBanco(alertas), new ObservadorDeNotificacaoPush(push)];
        var publicador = new PublicadorDeEstoqueBaixo(observadores);

        var gestor = new GestorDeEstoqueDeVenda(produtos, publicador);
        var registrador = new RegistradorDeVenda(fabrica, vendas);
        var servico = new ServicoDeVenda(gestor, registrador);

        return new AmbienteDeVenda
        {
            ProdutoId = produto.Id,
            Servico = servico,
            Vendas = vendas,
            Alertas = alertas,
            Push = push
        };
    }

    private sealed class AmbienteDeVenda
    {
        public int ProdutoId { get; init; }

        public ServicoDeVenda Servico { get; init; } = null!;

        public RepositorioDeVendaEmMemoria Vendas { get; init; } = null!;

        public RepositorioDeAlertaEmMemoria Alertas { get; init; } = null!;

        public NotificadorPushEspiao Push { get; init; } = null!;
    }
}
