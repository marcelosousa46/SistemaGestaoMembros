namespace SistemaGestaoMembros.Domain.Enums;

/// <summary>
/// Define os tipos de movimentação de pontos no programa de fidelidade
/// </summary>
public enum TipoMovimentoPonto
{
    /// <summary>
    /// Crédito de pontos (acréscimo)
    /// </summary>
    Credito = 1,

    /// <summary>
    /// Débito de pontos (redução)
    /// </summary>
    Debito = 2,

    /// <summary>
    /// Pontos adquiridos por pagamento de mensalidade
    /// </summary>
    PagamentoMensalidade = 3,

    /// <summary>
    /// Pontos utilizados em resgate de recompensa
    /// </summary>
    Resgate = 4,

    /// <summary>
    /// Estorno de pontos
    /// </summary>
    Estorno = 5,

    /// <summary>
    /// Expiração de pontos
    /// </summary>
    Expiracao = 6
}
