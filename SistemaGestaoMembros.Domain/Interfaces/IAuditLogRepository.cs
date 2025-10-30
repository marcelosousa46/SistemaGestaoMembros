using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface do repositório de Logs de Auditoria
/// </summary>
public interface IAuditLogRepository : IRepository<AuditLog>
{
    /// <summary>
    /// Obtém logs por usuário
    /// </summary>
    Task<IEnumerable<AuditLog>> ObterPorUsuarioAsync(int usuarioId, int quantidade = 100);

    /// <summary>
    /// Obtém logs por ação
    /// </summary>
    Task<IEnumerable<AuditLog>> ObterPorAcaoAsync(string acao, int quantidade = 100);

    /// <summary>
    /// Obtém logs por período
    /// </summary>
    Task<IEnumerable<AuditLog>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);
}
