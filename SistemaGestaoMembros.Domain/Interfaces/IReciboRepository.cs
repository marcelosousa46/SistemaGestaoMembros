using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface específica para o repositório de Recibos
/// </summary>
public interface IReciboRepository : IRepository<Recibo>
{
    /// <summary>
    /// Obtém recibo por número
    /// </summary>
    Task<Recibo?> ObterPorNumeroAsync(string numero);

    /// <summary>
    /// Obtém recibos por membro
    /// </summary>
    Task<IEnumerable<Recibo>> ObterPorMembroAsync(int membroId);

    /// <summary>
    /// Obtém recibos por status
    /// </summary>
    Task<IEnumerable<Recibo>> ObterPorStatusAsync(StatusRecibo status);

    /// <summary>
    /// Obtém recibos por período
    /// </summary>
    Task<IEnumerable<Recibo>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);

    /// <summary>
    /// Obtém o próximo número de recibo disponível
    /// </summary>
    Task<string> ObterProximoNumeroReciboAsync();
}
