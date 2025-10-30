using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface específica para o repositório de Mensalidades
/// </summary>
public interface IMensalidadeRepository : IRepository<Mensalidade>
{
    /// <summary>
    /// Obtém mensalidades por membro
    /// </summary>
    Task<IEnumerable<Mensalidade>> ObterPorMembroAsync(int membroId);

    /// <summary>
    /// Obtém mensalidades por status
    /// </summary>
    Task<IEnumerable<Mensalidade>> ObterPorStatusAsync(StatusMensalidade status);

    /// <summary>
    /// Obtém mensalidades vencidas
    /// </summary>
    Task<IEnumerable<Mensalidade>> ObterVencidasAsync();

    /// <summary>
    /// Obtém mensalidade por competência e membro
    /// </summary>
    Task<Mensalidade?> ObterPorCompetenciaEMembroAsync(int membroId, string competencia);

    /// <summary>
    /// Obtém mensalidades por período
    /// </summary>
    Task<IEnumerable<Mensalidade>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);
}
