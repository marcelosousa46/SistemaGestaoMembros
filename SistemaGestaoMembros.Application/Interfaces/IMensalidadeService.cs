using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Mensalidade;

namespace SistemaGestaoMembros.Application.Interfaces;

/// <summary>
/// Interface para o serviço de mensalidades
/// </summary>
public interface IMensalidadeService
{
    /// <summary>
    /// Cria uma nova mensalidade
    /// </summary>
    Task<Result<MensalidadeResponse>> CriarAsync(CriarMensalidadeRequest request);

    /// <summary>
    /// Registra o pagamento de uma mensalidade
    /// </summary>
    Task<Result<MensalidadeResponse>> PagarAsync(PagarMensalidadeRequest request);

    /// <summary>
    /// Obtém uma mensalidade por ID
    /// </summary>
    Task<Result<MensalidadeResponse>> ObterPorIdAsync(int id);

    /// <summary>
    /// Obtém mensalidades de um membro
    /// </summary>
    Task<Result<IEnumerable<MensalidadeResponse>>> ObterPorMembroAsync(int membroId);

    /// <summary>
    /// Obtém todas as mensalidades
    /// </summary>
    Task<Result<IEnumerable<MensalidadeResponse>>> ObterTodasAsync();

    /// <summary>
    /// Obtém mensalidades vencidas
    /// </summary>
    Task<Result<IEnumerable<MensalidadeResponse>>> ObterVencidasAsync();

    /// <summary>
    /// Cancela uma mensalidade
    /// </summary>
    Task<Result> CancelarAsync(int id);
}
