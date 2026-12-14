namespace TechStore.Infrastructure.Adapters;

public sealed class ConfiguracaoNtfy
{
    public const string Secao = "NotificacaoPush";

    public string UrlBase { get; set; } = "https://ntfy.sh";

    public string Topico { get; set; } = string.Empty;

    public bool Habilitado { get; set; }
}
