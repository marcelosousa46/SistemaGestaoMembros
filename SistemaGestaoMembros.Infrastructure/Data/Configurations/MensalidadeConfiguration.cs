using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração da entidade Mensalidade
/// </summary>
public class MensalidadeConfiguration : IEntityTypeConfiguration<Mensalidade>
{
    public void Configure(EntityTypeBuilder<Mensalidade> builder)
    {
        builder.ToTable("Mensalidades");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Competencia)
            .IsRequired()
            .HasMaxLength(7); // MM/YYYY

        builder.Property(m => m.DataVencimento)
            .IsRequired();

        builder.Property(m => m.ValorOriginal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(m => m.ValorDesconto)
            .HasPrecision(18, 2);

        builder.Property(m => m.ValorMulta)
            .HasPrecision(18, 2);

        builder.Property(m => m.ValorJuros)
            .HasPrecision(18, 2);

        builder.Property(m => m.ValorTotal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(m => m.ValorPago)
            .HasPrecision(18, 2);

        builder.Property(m => m.DataPagamento);

        builder.Property(m => m.FormaPagamento);

        builder.Property(m => m.Status)
            .IsRequired();

        builder.Property(m => m.NumeroRecibo)
            .HasMaxLength(50);

        builder.HasMany(m => m.RecibosItens)
            .WithOne(ri => ri.Mensalidade)
            .HasForeignKey(ri => ri.MensalidadeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
