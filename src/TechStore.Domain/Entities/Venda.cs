using TechStore.Domain.Enums;
using TechStore.Domain.Exceptions;
using TechStore.Domain.ValueObjects;

namespace TechStore.Domain.Entities;

public class Venda
{
    public int Id { get; private set; }

    public int ProdutoId { get; private set; }

    public string NomeProduto { get; private set; } = string.Empty;

    public int Quantidade { get; private set; }

    public decimal PrecoUnitario { get; private set; }

    public decimal ValorBruto { get; private set; }

    public decimal ValorDesconto { get; private set; }

    public decimal ValorFinal { get; private set; }

    public TipoDeDesconto TipoDeDesconto { get; private set; }

    public string? CodigoCupom { get; private set; }

    public DateTime DataVenda { get; private set; }

    private Venda()
    {
    }

    private Venda(DadosDaVenda dados)
    {
        var valorBruto = Math.Round(dados.PrecoUnitario * dados.Quantidade, 2);
        var desconto = Math.Round(dados.ValorDesconto, 2);

        ValidarDesconto(desconto, valorBruto);

        ProdutoId = dados.ProdutoId;
        NomeProduto = dados.NomeProduto;
        Quantidade = dados.Quantidade;
        PrecoUnitario = dados.PrecoUnitario;
        ValorBruto = valorBruto;
        ValorDesconto = desconto;
        ValorFinal = Math.Round(valorBruto - desconto, 2);
        TipoDeDesconto = dados.TipoDeDesconto;
        CodigoCupom = string.IsNullOrWhiteSpace(dados.CodigoCupom) ? null : dados.CodigoCupom.Trim().ToUpperInvariant();
        DataVenda = DateTime.UtcNow;
    }

    public static Venda Registrar(DadosDaVenda dados)
    {
        ValidarDados(dados);
        return new Venda(dados);
    }

    private static void ValidarDados(DadosDaVenda dados)
    {
        if (dados is null)
        {
            throw new ExcecaoDeDominio("Os dados da venda são obrigatórios.");
        }

        if (dados.Quantidade <= 0)
        {
            throw new ExcecaoDeDominio("A quantidade vendida deve ser maior que zero.");
        }

        if (dados.PrecoUnitario <= 0)
        {
            throw new ExcecaoDeDominio("O preço unitário da venda deve ser maior que zero.");
        }
    }

    private static void ValidarDesconto(decimal desconto, decimal valorBruto)
    {
        if (desconto < 0 || desconto > valorBruto)
        {
            throw new ExcecaoDeDominio("O desconto não pode ser negativo nem exceder o valor bruto da venda.");
        }
    }
}
