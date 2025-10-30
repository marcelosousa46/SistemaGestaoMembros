using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Application.DTOs.Mensalidade;

/// <summary>
/// DTO de resposta com os dados de uma mensalidade
/// </summary>
public class MensalidadeResponse
{
    public int Id { get; set; }
    public int MembroId { get; set; }
    public string NomeMembro { get; set; } = string.Empty;
    public int PlanoId { get; set; }
    public string NomePlano { get; set; } = string.Empty;
    public string Competencia { get; set; } = string.Empty;
    public DateTime DataVencimento { get; set; }
    public decimal ValorOriginal { get; set; }
    public decimal ValorDesconto { get; set; }
    public decimal ValorMulta { get; set; }
    public decimal ValorJuros { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal ValorPago { get; set; }
    public DateTime? DataPagamento { get; set; }
    public FormaPagamento? FormaPagamento { get; set; }
    public StatusMensalidade Status { get; set; }
    public string? NumeroRecibo { get; set; }
}
