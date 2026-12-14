using TechStore.Domain.Entities;
using TechStore.Domain.Interfaces;
using TechStore.Domain.ValueObjects;

namespace TechStore.UnitTests.Doubles;

public sealed class RepositorioDeProdutoEmMemoria : IRepositorioDeProduto
{
    private readonly List<Produto> _produtos = [];
    private int _proximoId = 1;

    public Task<IEnumerable<Produto>> ConsultarTodosAsync()
    {
        IEnumerable<Produto> ativos = _produtos.Where(produto => produto.Ativo).ToList();
        return Task.FromResult(ativos);
    }

    public Task<Produto?> ConsultarPorIdAsync(int id)
    {
        var produto = _produtos.FirstOrDefault(item => item.Id == id && item.Ativo);
        return Task.FromResult(produto);
    }

    public Task<Produto> AdicionarAsync(Produto produto)
    {
        var propriedadeId = typeof(Produto).GetProperty(nameof(Produto.Id));
        propriedadeId?.SetValue(produto, _proximoId++);
        _produtos.Add(produto);
        return Task.FromResult(produto);
    }

    public Task AtualizarAsync(Produto produto)
    {
        return Task.CompletedTask;
    }
}

public sealed class RepositorioDeVendaEmMemoria : IRepositorioDeVenda
{
    public List<Venda> Vendas { get; } = [];

    public Task<IEnumerable<Venda>> ConsultarTodasAsync()
    {
        return Task.FromResult<IEnumerable<Venda>>(Vendas);
    }

    public Task<Venda> AdicionarAsync(Venda venda)
    {
        Vendas.Add(venda);
        return Task.FromResult(venda);
    }
}

public sealed class RepositorioDeAlertaEmMemoria : IRepositorioDeAlertaDeEstoque
{
    public List<AlertaDeEstoque> Alertas { get; } = [];

    public Task<IEnumerable<AlertaDeEstoque>> ConsultarTodosAsync()
    {
        return Task.FromResult<IEnumerable<AlertaDeEstoque>>(Alertas);
    }

    public Task<AlertaDeEstoque> AdicionarAsync(AlertaDeEstoque alerta)
    {
        Alertas.Add(alerta);
        return Task.FromResult(alerta);
    }
}

public sealed class NotificadorPushEspiao : INotificadorPush
{
    public List<MensagemPush> MensagensEnviadas { get; } = [];

    public Task EnviarAsync(MensagemPush mensagem)
    {
        MensagensEnviadas.Add(mensagem);
        return Task.CompletedTask;
    }
}
