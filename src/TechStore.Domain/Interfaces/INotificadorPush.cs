using TechStore.Domain.ValueObjects;

namespace TechStore.Domain.Interfaces;

public interface INotificadorPush
{
    Task EnviarAsync(MensagemPush mensagem);
}
