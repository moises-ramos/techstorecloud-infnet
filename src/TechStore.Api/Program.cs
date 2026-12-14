using TechStore.Api.Extensions;

var construtor = WebApplication.CreateBuilder(args);

construtor.Logging.ClearProviders();
construtor.Logging.AddConsole();
construtor.Logging.AddDebug();

if (!string.IsNullOrEmpty(construtor.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
{
    construtor.Services.AddApplicationInsightsTelemetry();
}

construtor.Services.AdicionarInfraestrutura(construtor.Configuration);
construtor.Services.AdicionarAplicacaoEDominio();
construtor.Services.AdicionarAutenticacaoJwt(construtor.Configuration);
construtor.Services.AdicionarSwaggerComJwt();
construtor.Services.AdicionarPoliticaCors();
construtor.Services.AddControllers();

var aplicacao = construtor.Build();

aplicacao.ConfigurarPipelineHttp();
await aplicacao.AplicarMigracoesAsync();

aplicacao.Run();
