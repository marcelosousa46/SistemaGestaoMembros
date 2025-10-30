using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Fidelidade;

namespace SistemaGestaoMembros.Application.Interfaces;

/// <summary>
/// Interface para o serviço de programa de fidelidade
/// </summary>
public interface IFidelidadeService
{
    /// <summary>
    /// Obtém o programa de fidelidade de um membro
    /// </summary>
    Task<Result<ProgramaFidelidadeResponse>> ObterPorMembroAsync(int membroId);

    /// <summary>
    /// Adiciona pontos ao programa de fidelidade de um membro
    /// </summary>
    Task<Result> AdicionarPontosAsync(int membroId, int pontos, string descricao, int? mensalidadeId = null);

    /// <summary>
    /// Resgata uma recompensa
    /// </summary>
    Task<Result> ResgatarRecompensaAsync(ResgatarRecompensaRequest request);

    /// <summary>
    /// Obtém todas as recompensas disponíveis
    /// </summary>
    Task<Result<IEnumerable<RecompensaResponse>>> ObterRecompensasDisponiveisAsync();

    /// <summary>
    /// Aprova um resgate
    /// </summary>
    Task<Result> AprovarResgateAsync(int resgateId);

    /// <summary>
    /// Cancela um resgate
    /// </summary>
    Task<Result> CancelarResgateAsync(int resgateId);
}
