using TechStore.Domain.Entities;

namespace TechStore.Domain.Interfaces;

public interface IRepositorioDeVenda
{
    Task<IEnumerable<Venda>> ConsultarTodasAsync();

    Task<Venda> AdicionarAsync(Venda venda);
}
