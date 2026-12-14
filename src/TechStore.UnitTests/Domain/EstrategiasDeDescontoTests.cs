using TechStore.Domain.Enums;
using TechStore.Domain.Exceptions;
using TechStore.Domain.Interfaces;
using TechStore.Domain.Strategies;
using TechStore.Domain.ValueObjects;

namespace TechStore.UnitTests.Domain;

public sealed class EstrategiasDeDescontoTests
{
    [Fact]
    public void DescontoPadrao_DeveRetornarZero()
    {
        var estrategia = new DescontoPadrao();
        var contexto = new ContextoDeDesconto { Categoria = "Hardware", ValorBruto = 1000m };

        var desconto = estrategia.Calcular(contexto);

        Assert.Equal(0m, desconto);
    }

    [Theory]
    [InlineData("Cloud", 150)]
    [InlineData("Software", 100)]
    [InlineData("Hardware", 50)]
    public void DescontoPorCategoria_DeveAplicarPercentualDaCategoria(string categoria, decimal esperado)
    {
        var estrategia = new DescontoPorCategoria();
        var contexto = new ContextoDeDesconto { Categoria = categoria, ValorBruto = 1000m };

        var desconto = estrategia.Calcular(contexto);

        Assert.Equal(esperado, desconto);
    }

    [Fact]
    public void DescontoPorCupom_ComCupomValido_DeveCalcularPercentualCorreto()
    {
        var estrategia = new DescontoPorCupom();
        var contexto = new ContextoDeDesconto { ValorBruto = 200m, CodigoCupom = "TECH20" };

        var desconto = estrategia.Calcular(contexto);

        Assert.Equal(40m, desconto);
    }

    [Fact]
    public void DescontoPorCupom_ComCupomInvalido_DeveLancarExcecaoDeDominio()
    {
        var estrategia = new DescontoPorCupom();
        var contexto = new ContextoDeDesconto { ValorBruto = 200m, CodigoCupom = "INVALIDO" };

        Assert.Throws<ExcecaoDeDominio>(() => estrategia.Calcular(contexto));
    }

    [Fact]
    public void FabricaDeEstrategia_DeveResolverEstrategiaPeloTipo()
    {
        IEstrategiaDeDesconto[] estrategias = [new DescontoPadrao(), new DescontoPorCategoria(), new DescontoPorCupom()];
        var fabrica = new FabricaDeEstrategiaDeDesconto(estrategias);

        var estrategia = fabrica.Criar(TipoDeDesconto.Cupom);

        Assert.IsType<DescontoPorCupom>(estrategia);
    }
}
