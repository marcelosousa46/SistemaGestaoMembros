using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração da entidade Plano
/// </summary>
public class PlanoConfiguration : IEntityTypeConfiguration<Plano>
{
    public void Configure(EntityTypeBuilder<Plano> builder)
    {
        builder.ToTable("Planos");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nome)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(p => p.Nome)
            .IsUnique();

        builder.Property(p => p.Descricao)
            .HasMaxLength(500);

        builder.Property(p => p.ValorMensal)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(p => p.DiaVencimento)
            .IsRequired();

        builder.Property(p => p.Ativo)
            .IsRequired();

        builder.Property(p => p.PermiteDesconto)
            .IsRequired();

        builder.Property(p => p.DescontoMaximo)
            .HasPrecision(5, 2);

        builder.Property(p => p.MultiplicadorPontos)
            .HasPrecision(5, 2);

        builder.HasMany(p => p.MembrosPlanos)
            .WithOne(mp => mp.Plano)
            .HasForeignKey(mp => mp.PlanoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Mensalidades)
            .WithOne(m => m.Plano)
            .HasForeignKey(m => m.PlanoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
