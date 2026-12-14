using TechStore.Domain.Entities;

namespace TechStore.Domain.Interfaces;

public interface IRepositorioDeProduto
{
    Task<IEnumerable<Produto>> ConsultarTodosAsync();

    Task<Produto?> ConsultarPorIdAsync(int id);

    Task<Produto> AdicionarAsync(Produto produto);

    Task AtualizarAsync(Produto produto);
}
