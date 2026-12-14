using TechStore.Application.DTOs;
using TechStore.Application.Interfaces;
using TechStore.Application.Mappers;

namespace TechStore.Application.Services;

public sealed class ServicoDeVenda : IServicoDeVenda
{
    private readonly IGestorDeEstoqueDeVenda _gestorDeEstoque;
    private readonly IRegistradorDeVenda _registrador;

    public ServicoDeVenda(
        IGestorDeEstoqueDeVenda gestorDeEstoque,
        IRegistradorDeVenda registrador)
    {
        _gestorDeEstoque = gestorDeEstoque;
        _registrador = registrador;
    }

    public async Task<IEnumerable<VendaRespostaDto>> ConsultarTodasAsync()
    {
        var vendas = await _registrador.ConsultarTodasAsync();
        return vendas.Select(MapeadorDeVendaDto.ParaResposta);
    }

    public async Task<VendaRespostaDto> RegistrarAsync(VendaEntradaDto entrada)
    {
        var produto = await _gestorDeEstoque.ObterProdutoAtivoAsync(entrada.ProdutoId);

        produto.DebitarEstoque(entrada.Quantidade);

        var venda = await _registrador.RegistrarAsync(produto, entrada);
        await _gestorDeEstoque.ConfirmarBaixaAsync(produto);

        return MapeadorDeVendaDto.ParaResposta(venda);
    }
}
