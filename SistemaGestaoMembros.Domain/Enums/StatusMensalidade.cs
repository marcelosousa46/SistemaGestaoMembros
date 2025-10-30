namespace SistemaGestaoMembros.Domain.Enums;

/// <summary>
/// Define os possíveis status de uma mensalidade
/// </summary>
public enum StatusMensalidade
{
    /// <summary>
    /// Mensalidade pendente de pagamento
    /// </summary>
    Pendente = 1,

    /// <summary>
    /// Mensalidade paga
    /// </summary>
    Paga = 2,

    /// <summary>
    /// Mensalidade vencida
    /// </summary>
    Vencida = 3,

    /// <summary>
    /// Mensalidade cancelada
    /// </summary>
    Cancelada = 4,

    /// <summary>
    /// Mensalidade paga parcialmente
    /// </summary>
    PagamentoParcial = 5
}
