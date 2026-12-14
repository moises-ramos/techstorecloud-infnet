using TechStore.Application.DTOs;

namespace TechStore.Application.Interfaces;

public interface IServicoDeProduto
{
    Task<IEnumerable<ProdutoRespostaDto>> ConsultarTodosAsync();

    Task<ProdutoRespostaDto> ConsultarPorIdAsync(int id);

    Task<ProdutoRespostaDto> CriarAsync(ProdutoEntradaDto entrada);

    Task<ProdutoRespostaDto> AtualizarAsync(int id, ProdutoEntradaDto entrada);

    Task RemoverAsync(int id);
}
