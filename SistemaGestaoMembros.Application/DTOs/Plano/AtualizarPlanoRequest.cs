namespace SistemaGestaoMembros.Application.DTOs.Plano;

/// <summary>
/// DTO para atualização de um plano existente
/// </summary>
public class AtualizarPlanoRequest
{
    /// <summary>
    /// ID do plano
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nome do plano
    /// </summary>
    public string Nome { get; set; } = string.Empty;

    /// <summary>
    /// Descrição detalhada do plano
    /// </summary>
    public string Descricao { get; set; } = string.Empty;

    /// <summary>
    /// Valor mensal do plano
    /// </summary>
    public decimal ValorMensal { get; set; }

    /// <summary>
    /// Dia do mês para vencimento das mensalidades (1-28)
    /// </summary>
    public int DiaVencimento { get; set; }

    /// <summary>
    /// Indica se o plano permite desconto
    /// </summary>
    public bool PermiteDesconto { get; set; }

    /// <summary>
    /// Percentual máximo de desconto permitido (0-100)
    /// </summary>
    public decimal DescontoMaximo { get; set; }

    /// <summary>
    /// Multiplicador de pontos para o programa de fidelidade
    /// </summary>
    public decimal MultiplicadorPontos { get; set; }
}
