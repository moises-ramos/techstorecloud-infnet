using TechStore.Domain.Exceptions;
using TechStore.Domain.ValueObjects;

namespace TechStore.Domain.Entities;

public class AlertaDeEstoque
{
    public int Id { get; private set; }

    public int ProdutoId { get; private set; }

    public string NomeProduto { get; private set; } = string.Empty;

    public int QuantidadeRestante { get; private set; }

    public string Mensagem { get; private set; } = string.Empty;

    public DateTime DataCriacao { get; private set; }

    private AlertaDeEstoque()
    {
    }

    private AlertaDeEstoque(EventoDeEstoqueBaixo evento)
    {
        ProdutoId = evento.ProdutoId;
        NomeProduto = evento.NomeProduto;
        QuantidadeRestante = evento.QuantidadeAtual;
        Mensagem = $"Estoque crítico para '{evento.NomeProduto}': restam {evento.QuantidadeAtual} unidade(s).";
        DataCriacao = evento.OcorridoEm;
    }

    public static AlertaDeEstoque Criar(EventoDeEstoqueBaixo evento)
    {
        if (evento is null)
        {
            throw new ExcecaoDeDominio("O evento de estoque baixo é obrigatório.");
        }

        return new AlertaDeEstoque(evento);
    }
}
