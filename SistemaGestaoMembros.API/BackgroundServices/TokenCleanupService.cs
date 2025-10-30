using SistemaGestaoMembros.Domain.Interfaces;

namespace SistemaGestaoMembros.API.BackgroundServices;

/// <summary>
/// Serviço em background para limpeza de tokens expirados
/// </summary>
public class TokenCleanupService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<TokenCleanupService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromHours(24); // Executar a cada 24 horas

    public TokenCleanupService(
        IServiceProvider serviceProvider,
        ILogger<TokenCleanupService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Token Cleanup Service iniciado");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await LimparTokensExpirados();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao limpar tokens expirados");
            }

            // Aguardar o intervalo antes da próxima execução
            await Task.Delay(_interval, stoppingToken);
        }

        _logger.LogInformation("Token Cleanup Service finalizado");
    }

    private async Task LimparTokensExpirados()
    {
        _logger.LogInformation("Iniciando limpeza de tokens expirados...");

        using var scope = _serviceProvider.CreateScope();
        var refreshTokenRepository = scope.ServiceProvider.GetRequiredService<IRefreshTokenRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        try
        {
            // Obter todos os tokens
            var tokens = await refreshTokenRepository.ObterTodosAsync();

            // Filtrar tokens expirados ou revogados com mais de 30 dias
            var dataLimite = DateTime.UtcNow.AddDays(-30);
            var tokensParaRemover = tokens.Where(t =>
                (t.Revogado && t.DataRevogacao < dataLimite) ||
                (!t.Revogado && t.DataExpiracao < dataLimite)
            ).ToList();

            if (tokensParaRemover.Any())
            {
                foreach (var token in tokensParaRemover)
                {
                    refreshTokenRepository.Remover(token);
                }

                await unitOfWork.CommitAsync();

                _logger.LogInformation(
                    "Limpeza concluída: {Count} tokens removidos",
                    tokensParaRemover.Count);
            }
            else
            {
                _logger.LogInformation("Nenhum token expirado para remover");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar limpeza de tokens");
            throw;
        }
    }
}
