using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Infrastructure.Data;
using SistemaGestaoMembros.Infrastructure.Repositories;

namespace SistemaGestaoMembros.Infrastructure;

/// <summary>
/// Classe para configuração de injeção de dependências da camada Infrastructure
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adiciona os serviços da Infrastructure ao container de DI
    /// </summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Repositories
        services.AddScoped<IMembroRepository, MembroRepository>();
        services.AddScoped<IPlanoRepository, PlanoRepository>();
        services.AddScoped<IMensalidadeRepository, MensalidadeRepository>();
        services.AddScoped<IReciboRepository, ReciboRepository>();
        services.AddScoped<IProgramaFidelidadeRepository, ProgramaFidelidadeRepository>();
        services.AddScoped<IRecompensaRepository, RecompensaRepository>();
        services.AddScoped<IResgateRepository, ResgateRepository>();
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IAuditLogRepository, AuditLogRepository>();

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
