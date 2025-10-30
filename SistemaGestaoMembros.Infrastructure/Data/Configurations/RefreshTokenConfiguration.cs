using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração da entidade RefreshToken
/// </summary>
public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");

        builder.HasKey(rt => rt.Id);

        builder.Property(rt => rt.Id)
            .ValueGeneratedOnAdd();

        builder.Property(rt => rt.Token)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(rt => rt.Token)
            .IsUnique();

        builder.Property(rt => rt.DataCriacao)
            .IsRequired();

        builder.Property(rt => rt.DataExpiracao)
            .IsRequired();

        builder.Property(rt => rt.Revogado)
            .IsRequired();

        builder.Property(rt => rt.DataRevogacao);

        builder.Property(rt => rt.IpCliente)
            .HasMaxLength(50);

        builder.Property(rt => rt.UserAgent)
            .HasMaxLength(500);

        // Relacionamento com Usuario
        builder.HasOne(rt => rt.Usuario)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(rt => rt.UsuarioId);
    }
}
