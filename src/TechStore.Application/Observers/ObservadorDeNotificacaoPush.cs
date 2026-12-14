using TechStore.Domain.Interfaces;
using TechStore.Domain.ValueObjects;

namespace TechStore.Application.Observers;

public sealed class ObservadorDeNotificacaoPush : IObservadorDeEstoqueBaixo
{
    private readonly INotificadorPush _notificadorPush;

    public ObservadorDeNotificacaoPush(INotificadorPush notificadorPush)
    {
        _notificadorPush = notificadorPush;
    }

    public async Task NotificarAsync(EventoDeEstoqueBaixo evento)
    {
        var mensagem = new MensagemPush
        {
            Titulo = "TechStore — Alerta de Estoque Baixo",
            Corpo = $"O produto '{evento.NomeProduto}' atingiu estoque crítico: {evento.QuantidadeAtual} unidade(s) restante(s).",
            Prioridade = "high"
        };

        await _notificadorPush.EnviarAsync(mensagem);
    }
}
