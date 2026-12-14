using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStore.Domain.Entities;

namespace TechStore.Infrastructure.Mappings;

public sealed class MapeadorDeVenda : IEntityTypeConfiguration<Venda>
{
    public void Configure(EntityTypeBuilder<Venda> builder)
    {
        builder.ToTable("Vendas");
        builder.HasKey(venda => venda.Id);
        builder.Property(venda => venda.Id).ValueGeneratedOnAdd();

        ConfigurarValores(builder);
        ConfigurarDetalhes(builder);
    }

    private static void ConfigurarValores(EntityTypeBuilder<Venda> builder)
    {
        builder.Property(venda => venda.PrecoUnitario)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(venda => venda.ValorBruto)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(venda => venda.ValorDesconto)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(venda => venda.ValorFinal)
            .IsRequired()
            .HasColumnType("decimal(18,2)");
    }

    private static void ConfigurarDetalhes(EntityTypeBuilder<Venda> builder)
    {
        builder.Property(venda => venda.ProdutoId).IsRequired();

        builder.Property(venda => venda.NomeProduto)
            .IsRequired()
            .HasMaxLength(Produto.TamanhoMaximoNome)
            .HasColumnType($"nvarchar({Produto.TamanhoMaximoNome})");

        builder.Property(venda => venda.Quantidade).IsRequired();

        builder.Property(venda => venda.TipoDeDesconto)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(venda => venda.CodigoCupom)
            .HasMaxLength(50)
            .HasColumnType("nvarchar(50)");

        builder.Property(venda => venda.DataVenda)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(venda => venda.DataVenda)
            .HasDatabaseName("IX_Vendas_DataVenda");
    }
}
