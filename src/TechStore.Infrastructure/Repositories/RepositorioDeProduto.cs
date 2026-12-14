using Microsoft.EntityFrameworkCore;
using TechStore.Domain.Entities;
using TechStore.Domain.Interfaces;
using TechStore.Infrastructure.Data;

namespace TechStore.Infrastructure.Repositories;

public sealed class RepositorioDeProduto : IRepositorioDeProduto
{
    private readonly AppDbContext _contexto;

    public RepositorioDeProduto(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IEnumerable<Produto>> ConsultarTodosAsync()
    {
        return await _contexto.Produtos
            .Where(produto => produto.Ativo)
            .OrderByDescending(produto => produto.DataCriacao)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Produto?> ConsultarPorIdAsync(int id)
    {
        return await _contexto.Produtos
            .FirstOrDefaultAsync(produto => produto.Id == id && produto.Ativo);
    }

    public async Task<Produto> AdicionarAsync(Produto produto)
    {
        _contexto.Produtos.Add(produto);
        await _contexto.SaveChangesAsync();
        return produto;
    }

    public async Task AtualizarAsync(Produto produto)
    {
        _contexto.Produtos.Update(produto);
        await _contexto.SaveChangesAsync();
    }
}
