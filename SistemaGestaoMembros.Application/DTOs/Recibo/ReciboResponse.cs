using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Application.DTOs.Recibo;

/// <summary>
/// DTO de resposta com os dados de um recibo
/// </summary>
public class ReciboResponse
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public int MembroId { get; set; }
    public string NomeMembro { get; set; } = string.Empty;
    public DateTime DataEmissao { get; set; }
    public decimal ValorTotal { get; set; }
    public FormaPagamento FormaPagamento { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public StatusRecibo Status { get; set; }
    public List<ItemReciboResponse> Itens { get; set; } = new();
}

/// <summary>
/// DTO de resposta para item de recibo
/// </summary>
public class ItemReciboResponse
{
    public int Id { get; set; }
    public int? MensalidadeId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
}
