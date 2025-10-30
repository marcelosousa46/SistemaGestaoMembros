namespace SistemaGestaoMembros.Domain.Enums;

/// <summary>
/// Define as formas de pagamento disponíveis no sistema
/// </summary>
public enum FormaPagamento
{
    /// <summary>
    /// Pagamento em dinheiro
    /// </summary>
    Dinheiro = 1,

    /// <summary>
    /// Pagamento com cartão de débito
    /// </summary>
    CartaoDebito = 2,

    /// <summary>
    /// Pagamento com cartão de crédito
    /// </summary>
    CartaoCredito = 3,

    /// <summary>
    /// Pagamento via PIX
    /// </summary>
    Pix = 4,

    /// <summary>
    /// Pagamento via transferência bancária
    /// </summary>
    TransferenciaBancaria = 5,

    /// <summary>
    /// Pagamento via boleto bancário
    /// </summary>
    Boleto = 6,

    /// <summary>
    /// Pagamento via cheque
    /// </summary>
    Cheque = 7
}
