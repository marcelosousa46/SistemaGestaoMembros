using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração da entidade AuditLog
/// </summary>
public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");

        builder.HasKey(al => al.Id);

        builder.Property(al => al.Id)
            .ValueGeneratedOnAdd();

        builder.Property(al => al.Acao)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(al => al.NomeUsuario)
            .HasMaxLength(200);

        builder.Property(al => al.Entidade)
            .HasMaxLength(100);

        builder.Property(al => al.EntidadeId)
            .HasMaxLength(50);

        builder.Property(al => al.Descricao)
            .HasMaxLength(1000);

        builder.Property(al => al.DataHora)
            .IsRequired();

        builder.Property(al => al.IpCliente)
            .HasMaxLength(50);

        builder.Property(al => al.UserAgent)
            .HasMaxLength(500);

        builder.Property(al => al.DadosAdicionais);

        // Índices para otimizar consultas
        builder.HasIndex(al => al.UsuarioId);
        builder.HasIndex(al => al.Acao);
        builder.HasIndex(al => al.DataHora);
        builder.HasIndex(al => new { al.Entidade, al.EntidadeId });
    }
}
