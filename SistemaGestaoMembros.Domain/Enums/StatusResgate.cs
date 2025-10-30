namespace SistemaGestaoMembros.Domain.Enums;

/// <summary>
/// Define os possíveis status de um resgate de recompensa
/// </summary>
public enum StatusResgate
{
    /// <summary>
    /// Resgate solicitado, aguardando processamento
    /// </summary>
    Solicitado = 1,

    /// <summary>
    /// Resgate aprovado
    /// </summary>
    Aprovado = 2,

    /// <summary>
    /// Resgate concluído e entregue
    /// </summary>
    Concluido = 3,

    /// <summary>
    /// Resgate cancelado
    /// </summary>
    Cancelado = 4,

    /// <summary>
    /// Resgate rejeitado
    /// </summary>
    Rejeitado = 5
}
