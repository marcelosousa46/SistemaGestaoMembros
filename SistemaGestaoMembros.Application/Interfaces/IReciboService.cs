using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Recibo;

namespace SistemaGestaoMembros.Application.Interfaces;

/// <summary>
/// Interface para o serviço de recibos
/// </summary>
public interface IReciboService
{
    /// <summary>
    /// Cria um novo recibo
    /// </summary>
    Task<Result<ReciboResponse>> CriarAsync(CriarReciboRequest request);

    /// <summary>
    /// Obtém um recibo por ID
    /// </summary>
    Task<Result<ReciboResponse>> ObterPorIdAsync(int id);

    /// <summary>
    /// Obtém um recibo por número
    /// </summary>
    Task<Result<ReciboResponse>> ObterPorNumeroAsync(string numero);

    /// <summary>
    /// Obtém recibos de um membro
    /// </summary>
    Task<Result<IEnumerable<ReciboResponse>>> ObterPorMembroAsync(int membroId);

    /// <summary>
    /// Cancela um recibo
    /// </summary>
    Task<Result> CancelarAsync(int id);

    /// <summary>
    /// Estorna um recibo
    /// </summary>
    Task<Result> EstornarAsync(int id);
}
