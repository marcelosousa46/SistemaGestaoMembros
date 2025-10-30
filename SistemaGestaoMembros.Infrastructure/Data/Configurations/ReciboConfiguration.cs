using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração da entidade Recibo
/// </summary>
public class ReciboConfiguration : IEntityTypeConfiguration<Recibo>
{
    public void Configure(EntityTypeBuilder<Recibo> builder)
    {
        builder.ToTable("Recibos");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Numero)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(r => r.Numero)
            .IsUnique();

        builder.Property(r => r.DataEmissao)
            .IsRequired();

        builder.Property(r => r.ValorTotal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(r => r.FormaPagamento)
            .IsRequired();

        builder.Property(r => r.Descricao)
            .HasMaxLength(500);

        builder.Property(r => r.Status)
            .IsRequired();

        builder.HasMany(r => r.Itens)
            .WithOne(i => i.Recibo)
            .HasForeignKey(i => i.ReciboId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
