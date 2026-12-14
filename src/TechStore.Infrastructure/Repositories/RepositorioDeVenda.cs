using Microsoft.EntityFrameworkCore;
using TechStore.Domain.Entities;
using TechStore.Domain.Interfaces;
using TechStore.Infrastructure.Data;

namespace TechStore.Infrastructure.Repositories;

public sealed class RepositorioDeVenda : IRepositorioDeVenda
{
    private readonly AppDbContext _contexto;

    public RepositorioDeVenda(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IEnumerable<Venda>> ConsultarTodasAsync()
    {
        return await _contexto.Vendas
            .OrderByDescending(venda => venda.DataVenda)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Venda> AdicionarAsync(Venda venda)
    {
        _contexto.Vendas.Add(venda);
        await _contexto.SaveChangesAsync();
        return venda;
    }
}
