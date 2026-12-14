using TechStore.Domain.Exceptions;
using TechStore.Domain.ValueObjects;

namespace TechStore.Domain.Entities;

public class Produto
{
    public const int TamanhoMinimoNome = 2;
    public const int TamanhoMaximoNome = 200;
    public const int TamanhoMaximoDescricao = 1000;
    public const int TamanhoMaximoCategoria = 100;
    public const decimal PrecoMinimo = 0.01m;
    public const decimal PrecoMaximo = 999999.99m;
    public const int LimiteEstoqueCritico = 10;

    public int Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public string Descricao { get; private set; } = string.Empty;

    public string Categoria { get; private set; } = string.Empty;

    public decimal Preco { get; private set; }

    public int QuantidadeEstoque { get; private set; }

    public DateTime DataCriacao { get; private set; }

    public DateTime? DataAtualizacao { get; private set; }

    public bool Ativo { get; private set; }

    private Produto()
    {
    }

    private Produto(DadosDoProduto dados)
    {
        AplicarDados(dados);
        DataCriacao = DateTime.UtcNow;
        Ativo = true;
    }

    public static Produto Criar(DadosDoProduto dados)
    {
        ValidarDados(dados);
        return new Produto(dados);
    }

    public void Atualizar(DadosDoProduto dados)
    {
        GarantirAtivo();
        ValidarDados(dados);
        AplicarDados(dados);
        DataAtualizacao = DateTime.UtcNow;
    }

    public void DebitarEstoque(int quantidade)
    {
        GarantirAtivo();

        if (quantidade <= 0)
        {
            throw new ExcecaoDeDominio("A quantidade de saída deve ser maior que zero.");
        }

        if (quantidade > QuantidadeEstoque)
        {
            throw new ExcecaoDeDominio("Estoque insuficiente para concluir a venda.");
        }

        QuantidadeEstoque -= quantidade;
        DataAtualizacao = DateTime.UtcNow;
    }

    public void Desativar()
    {
        if (!Ativo)
        {
            return;
        }

        Ativo = false;
        DataAtualizacao = DateTime.UtcNow;
    }

    public bool EstaComEstoqueCritico()
    {
        return QuantidadeEstoque <= LimiteEstoqueCritico;
    }

    private void AplicarDados(DadosDoProduto dados)
    {
        Nome = dados.Nome.Trim();
        Descricao = dados.Descricao.Trim();
        Categoria = dados.Categoria.Trim();
        Preco = dados.Preco;
        QuantidadeEstoque = dados.QuantidadeEstoque;
    }

    private void GarantirAtivo()
    {
        if (!Ativo)
        {
            throw new ExcecaoDeDominio("Não é possível operar um produto inativo.");
        }
    }

    private static void ValidarDados(DadosDoProduto dados)
    {
        if (dados is null)
        {
            throw new ExcecaoDeDominio("Os dados do produto são obrigatórios.");
        }

        ValidarNome(dados.Nome);
        ValidarDescricao(dados.Descricao);
        ValidarCategoria(dados.Categoria);
        ValidarPreco(dados.Preco);
        ValidarEstoque(dados.QuantidadeEstoque);
    }

    private static void ValidarNome(string nome)
    {
        var texto = nome?.Trim() ?? string.Empty;

        if (texto.Length < TamanhoMinimoNome || texto.Length > TamanhoMaximoNome)
        {
            throw new ExcecaoDeDominio($"O nome deve ter entre {TamanhoMinimoNome} e {TamanhoMaximoNome} caracteres.");
        }
    }

    private static void ValidarDescricao(string descricao)
    {
        var texto = descricao?.Trim() ?? string.Empty;

        if (texto.Length > TamanhoMaximoDescricao)
        {
            throw new ExcecaoDeDominio($"A descrição deve ter no máximo {TamanhoMaximoDescricao} caracteres.");
        }
    }

    private static void ValidarCategoria(string categoria)
    {
        var texto = categoria?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(texto) || texto.Length > TamanhoMaximoCategoria)
        {
            throw new ExcecaoDeDominio($"A categoria é obrigatória e deve ter no máximo {TamanhoMaximoCategoria} caracteres.");
        }
    }

    private static void ValidarPreco(decimal preco)
    {
        if (preco < PrecoMinimo || preco > PrecoMaximo)
        {
            throw new ExcecaoDeDominio($"O preço deve estar entre R$ {PrecoMinimo:N2} e R$ {PrecoMaximo:N2}.");
        }
    }

    private static void ValidarEstoque(int quantidadeEstoque)
    {
        if (quantidadeEstoque < 0)
        {
            throw new ExcecaoDeDominio("A quantidade em estoque não pode ser negativa.");
        }
    }
}
