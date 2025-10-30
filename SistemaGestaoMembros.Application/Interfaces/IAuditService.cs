using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Audit;

namespace SistemaGestaoMembros.Application.Interfaces;

/// <summary>
/// Interface do serviço de auditoria
/// </summary>
public interface IAuditService
{
    /// <summary>
    /// Obtém logs de auditoria por usuário
    /// </summary>
    Task<Result<IEnumerable<AuditLogDto>>> ObterPorUsuarioAsync(int usuarioId, int quantidade = 100);

    /// <summary>
    /// Obtém logs de auditoria por ação
    /// </summary>
    Task<Result<IEnumerable<AuditLogDto>>> ObterPorAcaoAsync(string acao, int quantidade = 100);

    /// <summary>
    /// Obtém logs de auditoria por período
    /// </summary>
    Task<Result<IEnumerable<AuditLogDto>>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);

    /// <summary>
    /// Obtém todos os logs de auditoria com paginação
    /// </summary>
    Task<Result<IEnumerable<AuditLogDto>>> ObterTodosAsync(int pagina = 1, int tamanhoPagina = 50);
}
