using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Options;
using TechStore.Domain.Interfaces;
using TechStore.Domain.ValueObjects;

namespace TechStore.Infrastructure.Adapters;

public sealed class NtfyPushAdapter : INotificadorPush
{
    private readonly HttpClient _clienteHttp;
    private readonly ConfiguracaoNtfy _configuracao;

    public NtfyPushAdapter(HttpClient clienteHttp, IOptions<ConfiguracaoNtfy> opcoes)
    {
        _clienteHttp = clienteHttp;
        _configuracao = opcoes.Value;
    }

    public async Task EnviarAsync(MensagemPush mensagem)
    {
        if (!EstaConfigurado())
        {
            return;
        }

        using var requisicao = CriarRequisicao(mensagem);
        await EnviarComSegurancaAsync(requisicao);
    }

    private bool EstaConfigurado()
    {
        return _configuracao.Habilitado && !string.IsNullOrWhiteSpace(_configuracao.Topico);
    }

    private HttpRequestMessage CriarRequisicao(MensagemPush mensagem)
    {
        var urlDestino = $"{_configuracao.UrlBase.TrimEnd('/')}/{_configuracao.Topico.Trim()}";
        var requisicao = new HttpRequestMessage(HttpMethod.Post, urlDestino)
        {
            Content = new StringContent(mensagem.Corpo, Encoding.UTF8, "text/plain")
        };

        requisicao.Headers.TryAddWithoutValidation("Title", mensagem.Titulo);
        requisicao.Headers.TryAddWithoutValidation("Priority", mensagem.Prioridade);

        return requisicao;
    }

    private async Task EnviarComSegurancaAsync(HttpRequestMessage requisicao)
    {
        try
        {
            await _clienteHttp.SendAsync(requisicao);
        }
        catch (HttpRequestException excecao)
        {
            Trace.TraceWarning($"Falha ao enviar notificação push externa: {excecao.Message}");
        }
    }
}
