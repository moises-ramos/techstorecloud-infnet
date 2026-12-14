using System.Net;
using Microsoft.Extensions.Options;
using TechStore.Domain.ValueObjects;
using TechStore.Infrastructure.Adapters;

namespace TechStore.UnitTests.Infrastructure;

public sealed class NtfyPushAdapterTests
{
    [Fact]
    public async Task EnviarAsync_QuandoHabilitado_DeveEnviarRequisicaoPostParaTopico()
    {
        var manipulador = new ManipuladorHttpFalso();
        var cliente = new HttpClient(manipulador);
        var opcoes = Options.Create(new ConfiguracaoNtfy
        {
            UrlBase = "https://ntfy.sh",
            Topico = "techstore-teste",
            Habilitado = true
        });
        var adaptador = new NtfyPushAdapter(cliente, opcoes);

        await adaptador.EnviarAsync(new MensagemPush
        {
            Titulo = "Alerta de Estoque",
            Corpo = "Restam 5 unidades.",
            Prioridade = "high"
        });

        Assert.NotNull(manipulador.UltimaRequisicao);
        Assert.Equal(HttpMethod.Post, manipulador.UltimaRequisicao!.Method);
        Assert.Equal("https://ntfy.sh/techstore-teste", manipulador.UltimaRequisicao.RequestUri!.ToString());
        Assert.Equal("Restam 5 unidades.", manipulador.UltimoCorpo);
    }

    [Fact]
    public async Task EnviarAsync_QuandoDesabilitado_NaoDeveRealizarChamadaHttp()
    {
        var manipulador = new ManipuladorHttpFalso();
        var cliente = new HttpClient(manipulador);
        var opcoes = Options.Create(new ConfiguracaoNtfy { Habilitado = false, Topico = "techstore-teste" });
        var adaptador = new NtfyPushAdapter(cliente, opcoes);

        await adaptador.EnviarAsync(new MensagemPush { Titulo = "Teste", Corpo = "Corpo" });

        Assert.Null(manipulador.UltimaRequisicao);
    }

    private sealed class ManipuladorHttpFalso : HttpMessageHandler
    {
        public HttpRequestMessage? UltimaRequisicao { get; private set; }

        public string UltimoCorpo { get; private set; } = string.Empty;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            UltimaRequisicao = request;
            UltimoCorpo = request.Content is null
                ? string.Empty
                : await request.Content.ReadAsStringAsync(cancellationToken);

            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
