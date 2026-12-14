using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechStore.Domain.Entities;

namespace TechStore.Infrastructure.Mappings;

public sealed class MapeadorDeAlertaDeEstoque : IEntityTypeConfiguration<AlertaDeEstoque>
{
    public void Configure(EntityTypeBuilder<AlertaDeEstoque> builder)
    {
        builder.ToTable("AlertasDeEstoque");
        builder.HasKey(alerta => alerta.Id);
        builder.Property(alerta => alerta.Id).ValueGeneratedOnAdd();

        builder.Property(alerta => alerta.ProdutoId).IsRequired();

        builder.Property(alerta => alerta.NomeProduto)
            .IsRequired()
            .HasMaxLength(Produto.TamanhoMaximoNome)
            .HasColumnType($"nvarchar({Produto.TamanhoMaximoNome})");

        builder.Property(alerta => alerta.QuantidadeRestante).IsRequired();

        builder.Property(alerta => alerta.Mensagem)
            .IsRequired()
            .HasMaxLength(500)
            .HasColumnType("nvarchar(500)");

        builder.Property(alerta => alerta.DataCriacao)
            .IsRequired()
            .HasDefaultValueSql("GETUTCDATE()");

        builder.HasIndex(alerta => alerta.DataCriacao)
            .HasDatabaseName("IX_AlertasDeEstoque_DataCriacao");
    }
}
