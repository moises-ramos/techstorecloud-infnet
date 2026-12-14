using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;
using TechStore.Domain.Entities;
using TechStore.Domain.Interfaces;
using TechStore.Domain.ValueObjects;

namespace TechStore.Application.Services;

public sealed class RegistradorDeVenda : IRegistradorDeVenda
{
    private readonly IFabricaDeEstrategiaDeDesconto _fabricaDeDesconto;
    private readonly IRepositorioDeVenda _repositorio;

    public RegistradorDeVenda(
        IFabricaDeEstrategiaDeDesconto fabricaDeDesconto,
        IRepositorioDeVenda repositorio)
    {
        _fabricaDeDesconto = fabricaDeDesconto;
        _repositorio = repositorio;
    }

    public Task<IEnumerable<Venda>> ConsultarTodasAsync()
    {
        return _repositorio.ConsultarTodasAsync();
    }

    public async Task<Venda> RegistrarAsync(Produto produto, VendaEntradaDto entrada)
    {
        var dados = MontarDadosDaVenda(produto, entrada);
        var venda = Venda.Registrar(dados);
        return await _repositorio.AdicionarAsync(venda);
    }

    private DadosDaVenda MontarDadosDaVenda(Produto produto, VendaEntradaDto entrada)
    {
        var valorDesconto = CalcularDesconto(produto, entrada);

        return new DadosDaVenda
        {
            ProdutoId = produto.Id,
            NomeProduto = produto.Nome,
            Quantidade = entrada.Quantidade,
            PrecoUnitario = produto.Preco,
            ValorDesconto = valorDesconto,
            TipoDeDesconto = entrada.TipoDeDesconto,
            CodigoCupom = entrada.CodigoCupom
        };
    }

    private decimal CalcularDesconto(Produto produto, VendaEntradaDto entrada)
    {
        var estrategia = _fabricaDeDesconto.Criar(entrada.TipoDeDesconto);
        var contexto = new ContextoDeDesconto
        {
            Categoria = produto.Categoria,
            ValorBruto = Math.Round(produto.Preco * entrada.Quantidade, 2),
            CodigoCupom = entrada.CodigoCupom
        };

        return estrategia.Calcular(contexto);
    }
}
