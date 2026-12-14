using TechStore.Application.DTOs;
using TechStore.Domain.Entities;

namespace TechStore.Application.Mappers;

public static class MapeadorDeAlertaDto
{
    public static AlertaDeEstoqueDto ParaResposta(AlertaDeEstoque alerta)
    {
        return new AlertaDeEstoqueDto
        {
            Id = alerta.Id,
            ProdutoId = alerta.ProdutoId,
            NomeProduto = alerta.NomeProduto,
            QuantidadeRestante = alerta.QuantidadeRestante,
            Mensagem = alerta.Mensagem,
            DataCriacao = alerta.DataCriacao
        };
    }
}
