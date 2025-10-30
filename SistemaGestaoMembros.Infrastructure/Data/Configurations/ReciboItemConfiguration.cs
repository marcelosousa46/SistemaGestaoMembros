using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração da entidade ReciboItem
/// </summary>
public class ReciboItemConfiguration : IEntityTypeConfiguration<ReciboItem>
{
    public void Configure(EntityTypeBuilder<ReciboItem> builder)
    {
        builder.ToTable("RecibosItens");

        builder.HasKey(ri => ri.Id);

        builder.Property(ri => ri.Descricao)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(ri => ri.Valor)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.HasOne(ri => ri.Recibo)
            .WithMany(r => r.Itens)
            .HasForeignKey(ri => ri.ReciboId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ri => ri.Mensalidade)
            .WithMany(m => m.RecibosItens)
            .HasForeignKey(ri => ri.MensalidadeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
