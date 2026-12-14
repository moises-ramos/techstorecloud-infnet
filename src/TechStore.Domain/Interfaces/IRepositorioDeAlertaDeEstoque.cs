using TechStore.Domain.Entities;

namespace TechStore.Domain.Interfaces;

public interface IRepositorioDeAlertaDeEstoque
{
    Task<IEnumerable<AlertaDeEstoque>> ConsultarTodosAsync();

    Task<AlertaDeEstoque> AdicionarAsync(AlertaDeEstoque alerta);
}
