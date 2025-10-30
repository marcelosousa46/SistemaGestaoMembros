using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.ValueObjects;

namespace SistemaGestaoMembros.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração da entidade Usuario
/// </summary>
public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.Id)
            .ValueGeneratedOnAdd();

        builder.Property(u => u.Nome)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(200)
            .HasConversion(
                email => email.Valor,
                valor => Email.Criar(valor))
            .HasColumnName("Email");

        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.Property(u => u.SenhaHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(u => u.Ativo)
            .IsRequired();

        builder.Property(u => u.DataCriacao)
            .IsRequired();

        builder.Property(u => u.DataAtualizacao);

        builder.Property(u => u.DataUltimoLogin);

        builder.Property(u => u.Roles)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(u => u.ResetToken)
            .HasMaxLength(500);

        builder.Property(u => u.ResetTokenExpiracao);

        // Relacionamento com RefreshTokens
        builder.HasMany(u => u.RefreshTokens)
            .WithOne(rt => rt.Usuario)
            .HasForeignKey(rt => rt.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
