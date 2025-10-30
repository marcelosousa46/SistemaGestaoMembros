using Microsoft.Extensions.DependencyInjection;
using SistemaGestaoMembros.Application.Interfaces;
using SistemaGestaoMembros.Application.Services;

namespace SistemaGestaoMembros.Application;

/// <summary>
/// Classe para configuração de injeção de dependências da camada Application
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Adiciona os serviços da Application ao container de DI
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Services
        services.AddScoped<IMembroService, MembroService>();
        services.AddScoped<IMensalidadeService, MensalidadeService>();
        services.AddScoped<IReciboService, ReciboService>();
        services.AddScoped<IFidelidadeService, FidelidadeService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IPlanoService, PlanoService>();

        return services;
    }
}
