namespace SistemaGestaoMembros.Application.DTOs.Plano;

/// <summary>
/// DTO para criação/atualização de plano
/// </summary>
public class PlanoRequest
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal ValorMensal { get; set; }
    public int DiaVencimento { get; set; }
    public bool PermiteDesconto { get; set; }
    public decimal DescontoMaximo { get; set; }
    public decimal MultiplicadorPontos { get; set; }
}
