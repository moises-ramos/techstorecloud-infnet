using Microsoft.EntityFrameworkCore;
using TechStore.Domain.Entities;
using TechStore.Domain.Interfaces;
using TechStore.Infrastructure.Data;

namespace TechStore.Infrastructure.Repositories;

public sealed class RepositorioDeAlertaDeEstoque : IRepositorioDeAlertaDeEstoque
{
    private readonly AppDbContext _contexto;

    public RepositorioDeAlertaDeEstoque(AppDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IEnumerable<AlertaDeEstoque>> ConsultarTodosAsync()
    {
        return await _contexto.AlertasDeEstoque
            .OrderByDescending(alerta => alerta.DataCriacao)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<AlertaDeEstoque> AdicionarAsync(AlertaDeEstoque alerta)
    {
        _contexto.AlertasDeEstoque.Add(alerta);
        await _contexto.SaveChangesAsync();
        return alerta;
    }
}
