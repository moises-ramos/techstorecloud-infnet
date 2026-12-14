using TechStore.Application.DTOs;

namespace TechStore.Application.Interfaces;

public interface IServicoDeVenda
{
    Task<IEnumerable<VendaRespostaDto>> ConsultarTodasAsync();

    Task<VendaRespostaDto> RegistrarAsync(VendaEntradaDto entrada);
}
