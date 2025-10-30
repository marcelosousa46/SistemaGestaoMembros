using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Infrastructure.Data;

/// <summary>
/// Contexto do banco de dados da aplicação
/// </summary>
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Membro> Membros => Set<Membro>();
    public DbSet<Plano> Planos => Set<Plano>();
    public DbSet<MembroPlano> MembrosPlanos => Set<MembroPlano>();
    public DbSet<Mensalidade> Mensalidades => Set<Mensalidade>();
    public DbSet<Recibo> Recibos => Set<Recibo>();
    public DbSet<ReciboItem> RecibosItens => Set<ReciboItem>();
    public DbSet<ProgramaFidelidade> ProgramasFidelidade => Set<ProgramaFidelidade>();
    public DbSet<HistoricoPontos> HistoricosPontos => Set<HistoricoPontos>();
    public DbSet<Recompensa> Recompensas => Set<Recompensa>();
    public DbSet<Resgate> Resgates => Set<Resgate>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplicar todas as configurações do assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
