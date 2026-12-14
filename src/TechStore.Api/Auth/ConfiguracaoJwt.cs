namespace TechStore.Api.Auth;

public sealed class ConfiguracaoJwt
{
    public const string Secao = "AutenticacaoJwt";

    public string ChaveSecreta { get; set; } = string.Empty;

    public string Emissor { get; set; } = "TechStore.Api";

    public string Publico { get; set; } = "TechStore.Web";

    public int ExpiracaoEmMinutos { get; set; } = 120;
}
