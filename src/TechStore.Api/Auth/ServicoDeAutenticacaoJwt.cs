using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;

namespace TechStore.Api.Auth;

public sealed class ServicoDeAutenticacaoJwt : IServicoDeAutenticacao
{
    private static readonly IReadOnlyDictionary<string, CredencialDeUsuario> UsuariosPadrao =
        new Dictionary<string, CredencialDeUsuario>(StringComparer.OrdinalIgnoreCase)
        {
            ["admin"] = new() { Usuario = "admin", Senha = "TechStore@2026", Perfil = "Administrador" },
            ["estoque"] = new() { Usuario = "estoque", Senha = "Estoque@2026", Perfil = "AnalistaDeEstoque" },
            ["vendedor"] = new() { Usuario = "vendedor", Senha = "Vendas@2026", Perfil = "Vendedor" }
        };

    private readonly ConfiguracaoJwt _configuracao;

    public ServicoDeAutenticacaoJwt(IOptions<ConfiguracaoJwt> opcoes)
    {
        _configuracao = opcoes.Value;
    }

    public LoginRespostaDto Autenticar(LoginEntradaDto entrada)
    {
        var credencial = ValidarCredenciais(entrada);
        var expiracao = DateTime.UtcNow.AddMinutes(_configuracao.ExpiracaoEmMinutos);
        var token = GerarToken(credencial, expiracao);

        return new LoginRespostaDto
        {
            Token = token,
            Usuario = credencial.Usuario,
            Perfil = credencial.Perfil,
            ExpiraEm = expiracao
        };
    }

    private static CredencialDeUsuario ValidarCredenciais(LoginEntradaDto entrada)
    {
        var usuario = entrada.Usuario?.Trim() ?? string.Empty;
        var encontrado = UsuariosPadrao.TryGetValue(usuario, out var credencial);

        if (!encontrado || credencial!.Senha != entrada.Senha)
        {
            throw new UnauthorizedAccessException("Usuário ou senha inválidos.");
        }

        return credencial;
    }

    private string GerarToken(CredencialDeUsuario credencial, DateTime expiracao)
    {
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuracao.ChaveSecreta));
        var credenciaisAssinatura = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
        var declaracoes = CriarDeclaracoes(credencial);

        var token = new JwtSecurityToken(
            issuer: _configuracao.Emissor,
            audience: _configuracao.Publico,
            claims: declaracoes,
            expires: expiracao,
            signingCredentials: credenciaisAssinatura);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static Claim[] CriarDeclaracoes(CredencialDeUsuario credencial)
    {
        return
        [
            new Claim(ClaimTypes.Name, credencial.Usuario),
            new Claim(ClaimTypes.Role, credencial.Perfil)
        ];
    }
}
