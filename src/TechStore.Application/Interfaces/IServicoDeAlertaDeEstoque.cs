using TechStore.Application.DTOs;

namespace TechStore.Application.Interfaces;

public interface IServicoDeAlertaDeEstoque
{
    Task<IEnumerable<AlertaDeEstoqueDto>> ConsultarTodosAsync();
}
