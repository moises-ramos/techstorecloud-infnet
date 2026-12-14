using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStore.Domain.Entities;

namespace TechStore.Infrastructure.Mappings;

public sealed class MapeadorDeProduto : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.ToTable("Produtos");
        builder.HasKey(produto => produto.Id);
        builder.Property(produto => produto.Id).ValueGeneratedOnAdd();

        ConfigurarPropriedadesDeTexto(builder);
        ConfigurarValoresEAuditoria(builder);
        ConfigurarIndices(builder);
    }

    private static void ConfigurarPropriedadesDeTexto(EntityTypeBuilder<Produto> builder)
    {
        builder.Property(produto => produto.Nome)
            .IsRequired()
            .HasMaxLength(Produto.TamanhoMaximoNome)
            .HasColumnType($"nvarchar({Produto.TamanhoMaximoNome})");

        builder.Property(produto => produto.Descricao)
            .HasMaxLength(Produto.TamanhoMaximoDescricao)
            .HasColumnType($"nvarchar({Produto.TamanhoMaximoDescricao})");

        builder.Property(produto => produto.Categoria)
            .IsRequired()
            .HasMaxLength(Produto.TamanhoMaximoCategoria)
            .HasColumnType($"nvarchar({Produto.TamanhoMaximoCategoria})");
    }

    private static void ConfigurarValoresEAuditoria(EntityTypeBuilder<Produto> builder)
    {
        builder.Property(produto => produto.Preco)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(produto => produto.QuantidadeEstoque)
            .IsRequired();

        builder.Property(produto => produto.DataCriacao)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.Property(produto => produto.DataAtualizacao);

        builder.Property(produto => produto.Ativo)
            .IsRequired()
            .HasDefaultValue(true);
    }

    private static void ConfigurarIndices(EntityTypeBuilder<Produto> builder)
    {
        builder.HasIndex(produto => produto.Categoria)
            .HasDatabaseName("IX_Produtos_Categoria");

        builder.HasIndex(produto => produto.Ativo)
            .HasDatabaseName("IX_Produtos_Ativo");
    }
}
