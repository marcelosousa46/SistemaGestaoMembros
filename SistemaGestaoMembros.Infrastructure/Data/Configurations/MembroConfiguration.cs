using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.ValueObjects;

namespace SistemaGestaoMembros.Infrastructure.Data.Configurations;

/// <summary>
/// Configuração da entidade Membro
/// </summary>
public class MembroConfiguration : IEntityTypeConfiguration<Membro>
{
    public void Configure(EntityTypeBuilder<Membro> builder)
    {
        builder.ToTable("Membros");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Id)
            .ValueGeneratedOnAdd();

        builder.Property(m => m.Codigo)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(m => m.Codigo)
            .IsUnique();

        builder.Property(m => m.Nome)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.CPF)
            .IsRequired()
            .HasMaxLength(11)
            .HasConversion(
                cpf => cpf.Valor,
                valor => Cpf.Criar(valor))
            .HasColumnName("CPF");

        builder.HasIndex(m => m.CPF)
            .IsUnique();

        builder.Property(m => m.RG)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(m => m.DataNascimento)
            .IsRequired();

        builder.Property(m => m.Email)
            .IsRequired()
            .HasMaxLength(200)
            .HasConversion(
                email => email.Valor,
                valor => Email.Criar(valor));

        builder.Property(m => m.Telefone)
            .HasMaxLength(20);

        builder.Property(m => m.Celular)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(m => m.Logradouro)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.Numero)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(m => m.Complemento)
            .HasMaxLength(100);

        builder.Property(m => m.Bairro)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.Cidade)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.Estado)
            .IsRequired()
            .HasMaxLength(2);

        builder.Property(m => m.CEP)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(m => m.Status)
            .IsRequired();

        builder.Property(m => m.DataCadastro)
            .IsRequired();

        builder.Property(m => m.Observacoes)
            .HasMaxLength(1000);

        // Relacionamentos
        builder.HasMany(m => m.MembrosPlanos)
            .WithOne(mp => mp.Membro)
            .HasForeignKey(mp => mp.MembroId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.Mensalidades)
            .WithOne(me => me.Membro)
            .HasForeignKey(me => me.MembroId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(m => m.Recibos)
            .WithOne(r => r.Membro)
            .HasForeignKey(r => r.MembroId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.ProgramaFidelidade)
            .WithOne(pf => pf.Membro)
            .HasForeignKey<ProgramaFidelidade>(pf => pf.MembroId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(m => m.HistoricosPontos)
            .WithOne(hp => hp.Membro)
            .HasForeignKey(hp => hp.MembroId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(m => m.Resgates)
            .WithOne(r => r.Membro)
            .HasForeignKey(r => r.MembroId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
