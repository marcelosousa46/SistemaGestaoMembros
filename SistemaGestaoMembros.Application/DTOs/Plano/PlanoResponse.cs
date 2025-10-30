namespace SistemaGestaoMembros.Application.DTOs.Plano;

/// <summary>
/// DTO de resposta com os dados de um plano
/// </summary>
public class PlanoResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal ValorMensal { get; set; }
    public int DiaVencimento { get; set; }
    public bool Ativo { get; set; }
    public bool PermiteDesconto { get; set; }
    public decimal DescontoMaximo { get; set; }
    public decimal MultiplicadorPontos { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataAtualizacao { get; set; }
}
