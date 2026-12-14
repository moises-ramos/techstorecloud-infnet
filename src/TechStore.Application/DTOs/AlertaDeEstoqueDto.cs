namespace TechStore.Application.DTOs;

public class AlertaDeEstoqueDto
{
    public int Id { get; set; }

    public int ProdutoId { get; set; }

    public string NomeProduto { get; set; } = string.Empty;

    public int QuantidadeRestante { get; set; }

    public string Mensagem { get; set; } = string.Empty;

    public DateTime DataCriacao { get; set; }
}
