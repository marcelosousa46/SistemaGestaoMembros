namespace SistemaGestaoMembros.Application.DTOs.Fidelidade;

/// <summary>
/// DTO de resposta com os dados de uma recompensa
/// </summary>
public class RecompensaResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public int PontosNecessarios { get; set; }
    public bool Ativo { get; set; }
    public int? QuantidadeDisponivel { get; set; }
    public bool EstaDisponivel { get; set; }
}
