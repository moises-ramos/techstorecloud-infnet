using TechStore.Application.DTOs;
using TechStore.Domain.Entities;

namespace TechStore.Application.Interfaces;

public interface IRegistradorDeVenda
{
    Task<IEnumerable<Venda>> ConsultarTodasAsync();

    Task<Venda> RegistrarAsync(Produto produto, VendaEntradaDto entrada);
}
