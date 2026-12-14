using TechStore.Domain.Entities;

namespace TechStore.Application.Interfaces;

public interface IGestorDeEstoqueDeVenda
{
    Task<Produto> ObterProdutoAtivoAsync(int produtoId);

    Task ConfirmarBaixaAsync(Produto produto);
}
