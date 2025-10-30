namespace SistemaGestaoMembros.Application.DTOs.Audit;

/// <summary>
/// DTO para exibição de logs de auditoria
/// </summary>
public class AuditLogDto
{
    public int Id { get; set; }
    public int? UsuarioId { get; set; }
    public string? NomeUsuario { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string? Entidade { get; set; }
    public string? EntidadeId { get; set; }
    public string? Descricao { get; set; }
    public DateTime DataHora { get; set; }
    public string? IpCliente { get; set; }
    public string? UserAgent { get; set; }
    public string? DadosAdicionais { get; set; }
}
