using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Application.DTOs.Recibo;

/// <summary>
/// DTO para criação de recibo
/// </summary>
public class CriarReciboRequest
{
    public int MembroId { get; set; }
    public decimal ValorTotal { get; set; }
    public FormaPagamento FormaPagamento { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public List<ItemReciboRequest> Itens { get; set; } = new();
}

/// <summary>
/// DTO para item de recibo
/// </summary>
public class ItemReciboRequest
{
    public int? MensalidadeId { get; set; }
    public string Descricao { get; set; } = string.Empty;
    public decimal Valor { get; set; }
}
