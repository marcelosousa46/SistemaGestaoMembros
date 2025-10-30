namespace SistemaGestaoMembros.Application.DTOs.Fidelidade;

/// <summary>
/// DTO para resgate de recompensa
/// </summary>
public class ResgatarRecompensaRequest
{
    public int MembroId { get; set; }
    public int RecompensaId { get; set; }
}
