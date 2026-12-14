namespace TechStore.Domain.ValueObjects;

public sealed class MensagemPush
{
    public string Titulo { get; init; } = string.Empty;

    public string Corpo { get; init; } = string.Empty;

    public string Prioridade { get; init; } = "default";
}
