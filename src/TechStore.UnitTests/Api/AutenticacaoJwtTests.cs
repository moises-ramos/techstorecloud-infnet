using Microsoft.Extensions.Options;
using TechStore.Api.Auth;
using TechStore.Application.DTOs;

namespace TechStore.UnitTests.Api;

public sealed class AutenticacaoJwtTests
{
    [Fact]
    public void Autenticar_ComCredenciaisValidas_DeveGerarTokenJwt()
    {
        var servico = CriarServico();
        var entrada = new LoginEntradaDto { Usuario = "admin", Senha = "TechStore@2026" };

        var resposta = servico.Autenticar(entrada);

        Assert.False(string.IsNullOrWhiteSpace(resposta.Token));
        Assert.Equal("Administrador", resposta.Perfil);
    }

    [Fact]
    public void Autenticar_ComSenhaInvalida_DeveLancarUnauthorizedAccessException()
    {
        var servico = CriarServico();
        var entrada = new LoginEntradaDto { Usuario = "admin", Senha = "errada" };

        Assert.Throws<UnauthorizedAccessException>(() => servico.Autenticar(entrada));
    }

    private static ServicoDeAutenticacaoJwt CriarServico()
    {
        var opcoes = Options.Create(new ConfiguracaoJwt
        {
            ChaveSecreta = "Chave-Secreta-De-Testes-Unitarios-TechStore-2026!",
            Emissor = "TechStore.Api",
            Publico = "TechStore.Web",
            ExpiracaoEmMinutos = 60
        });

        return new ServicoDeAutenticacaoJwt(opcoes);
    }
}
