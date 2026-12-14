namespace TechStore.Api.Auth;

public sealed class CredencialDeUsuario
{
    public string Usuario { get; init; } = string.Empty;

    public string Senha { get; init; } = string.Empty;

    public string Perfil { get; init; } = string.Empty;
}
