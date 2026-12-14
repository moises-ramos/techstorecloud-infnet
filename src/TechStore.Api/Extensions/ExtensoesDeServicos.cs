using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using TechStore.Api.Auth;
using TechStore.Application.Interfaces;
using TechStore.Application.Observers;
using TechStore.Application.Services;
using TechStore.Domain.Interfaces;
using TechStore.Domain.Strategies;
using TechStore.Infrastructure.Adapters;
using TechStore.Infrastructure.Data;
using TechStore.Infrastructure.Repositories;

namespace TechStore.Api.Extensions;

public static class ExtensoesDeServicos
{
    public static IServiceCollection AdicionarInfraestrutura(
        this IServiceCollection servicos,
        IConfiguration configuracao)
    {
        ConfigurarBancoDeDados(servicos, configuracao);
        ConfigurarNotificacaoPush(servicos, configuracao);
        RegistrarRepositorios(servicos);
        servicos.AddHealthChecks().AddDbContextCheck<AppDbContext>("sqlserver");

        return servicos;
    }

    public static IServiceCollection AdicionarAplicacaoEDominio(this IServiceCollection servicos)
    {
        RegistrarEstrategiasDeDesconto(servicos);
        RegistrarObservadoresDeEstoque(servicos);
        RegistrarServicosDeAplicacao(servicos);

        return servicos;
    }

    public static IServiceCollection AdicionarAutenticacaoJwt(
        this IServiceCollection servicos,
        IConfiguration configuracao)
    {
        servicos.Configure<ConfiguracaoJwt>(configuracao.GetSection(ConfiguracaoJwt.Secao));
        servicos.AddScoped<IServicoDeAutenticacao, ServicoDeAutenticacaoJwt>();

        var jwt = configuracao.GetSection(ConfiguracaoJwt.Secao).Get<ConfiguracaoJwt>() ?? new ConfiguracaoJwt();
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.ChaveSecreta));

        servicos.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(opcoes =>
            {
                opcoes.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwt.Emissor,
                    ValidAudience = jwt.Publico,
                    IssuerSigningKey = chave
                };
            });

        return servicos;
    }

    public static IServiceCollection AdicionarSwaggerComJwt(this IServiceCollection servicos)
    {
        servicos.AddEndpointsApiExplorer();
        servicos.AddSwaggerGen(opcoes =>
        {
            opcoes.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "TechStore API",
                Version = "v1",
                Description = "API de Catálogo, Estoque e Vendas — TechStore Cloud"
            });

            ConfigurarSegurancaSwagger(opcoes);
        });

        return servicos;
    }

    public static IServiceCollection AdicionarPoliticaCors(this IServiceCollection servicos)
    {
        servicos.AddCors(opcoes =>
        {
            opcoes.AddPolicy("PermitirFrontend", politica =>
            {
                politica.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
            });
        });

        return servicos;
    }

    private static void ConfigurarBancoDeDados(IServiceCollection servicos, IConfiguration configuracao)
    {
        servicos.AddDbContext<AppDbContext>(opcoes =>
            opcoes.UseSqlServer(
                configuracao.GetConnectionString("TechStoreDb"),
                sql => sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null)));
    }

    private static void ConfigurarNotificacaoPush(IServiceCollection servicos, IConfiguration configuracao)
    {
        servicos.Configure<ConfiguracaoNtfy>(configuracao.GetSection(ConfiguracaoNtfy.Secao));
        servicos.AddHttpClient<INotificadorPush, NtfyPushAdapter>();
    }

    private static void RegistrarRepositorios(IServiceCollection servicos)
    {
        servicos.AddScoped<IRepositorioDeProduto, RepositorioDeProduto>();
        servicos.AddScoped<IRepositorioDeVenda, RepositorioDeVenda>();
        servicos.AddScoped<IRepositorioDeAlertaDeEstoque, RepositorioDeAlertaDeEstoque>();
    }

    private static void RegistrarEstrategiasDeDesconto(IServiceCollection servicos)
    {
        servicos.AddScoped<IEstrategiaDeDesconto, DescontoPadrao>();
        servicos.AddScoped<IEstrategiaDeDesconto, DescontoPorCategoria>();
        servicos.AddScoped<IEstrategiaDeDesconto, DescontoPorCupom>();
        servicos.AddScoped<IFabricaDeEstrategiaDeDesconto, FabricaDeEstrategiaDeDesconto>();
    }

    private static void RegistrarObservadoresDeEstoque(IServiceCollection servicos)
    {
        servicos.AddScoped<IObservadorDeEstoqueBaixo, ObservadorDeAlertaEmBanco>();
        servicos.AddScoped<IObservadorDeEstoqueBaixo, ObservadorDeNotificacaoPush>();
        servicos.AddScoped<IPublicadorDeEstoqueBaixo, PublicadorDeEstoqueBaixo>();
    }

    private static void RegistrarServicosDeAplicacao(IServiceCollection servicos)
    {
        servicos.AddScoped<IServicoDeProduto, ServicoDeProduto>();
        servicos.AddScoped<IGestorDeEstoqueDeVenda, GestorDeEstoqueDeVenda>();
        servicos.AddScoped<IRegistradorDeVenda, RegistradorDeVenda>();
        servicos.AddScoped<IServicoDeVenda, ServicoDeVenda>();
        servicos.AddScoped<IServicoDeAlertaDeEstoque, ServicoDeAlertaDeEstoque>();
    }

    private static void ConfigurarSegurancaSwagger(Swashbuckle.AspNetCore.SwaggerGen.SwaggerGenOptions opcoes)
    {
        var esquema = new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Informe o token JWT gerado em POST /api/autenticacao/login."
        };

        opcoes.AddSecurityDefinition("Bearer", esquema);
        opcoes.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            [new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            }] = Array.Empty<string>()
        });
    }
}
