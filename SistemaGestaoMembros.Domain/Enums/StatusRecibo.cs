namespace SistemaGestaoMembros.Domain.Enums;

/// <summary>
/// Define os possíveis status de um recibo
/// </summary>
public enum StatusRecibo
{
    /// <summary>
    /// Recibo emitido e válido
    /// </summary>
    Emitido = 1,

    /// <summary>
    /// Recibo cancelado
    /// </summary>
    Cancelado = 2,

    /// <summary>
    /// Recibo estornado
    /// </summary>
    Estornado = 3
}
