using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Application.DTOs.Mensalidade;

/// <summary>
/// DTO para registro de pagamento de mensalidade
/// </summary>
public class PagarMensalidadeRequest
{
    public int MensalidadeId { get; set; }
    public decimal ValorPago { get; set; }
    public FormaPagamento FormaPagamento { get; set; }
    public DateTime DataPagamento { get; set; }
    public decimal ValorDesconto { get; set; }
    public decimal ValorMulta { get; set; }
    public decimal ValorJuros { get; set; }
}
