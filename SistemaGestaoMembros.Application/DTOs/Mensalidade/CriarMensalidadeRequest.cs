namespace SistemaGestaoMembros.Application.DTOs.Mensalidade;

/// <summary>
/// DTO para criação de mensalidade
/// </summary>
public class CriarMensalidadeRequest
{
    public int MembroId { get; set; }
    public int PlanoId { get; set; }
    public string Competencia { get; set; } = string.Empty;
    public DateTime DataVencimento { get; set; }
    public decimal ValorOriginal { get; set; }
}
