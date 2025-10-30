namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Entidade de log de auditoria
/// </summary>
public class AuditLog : EntityBase
{
    /// <summary>
    /// ID do usuário que executou a ação (pode ser null para ações anônimas)
    /// </summary>
    public int? UsuarioId { get; private set; }

    /// <summary>
    /// Nome do usuário (para histórico)
    /// </summary>
    public string? NomeUsuario { get; private set; }

    /// <summary>
    /// Ação executada
    /// </summary>
    public string Acao { get; private set; }

    /// <summary>
    /// Entidade afetada
    /// </summary>
    public string? Entidade { get; private set; }

    /// <summary>
    /// ID da entidade afetada
    /// </summary>
    public string? EntidadeId { get; private set; }

    /// <summary>
    /// Descrição detalhada da ação
    /// </summary>
    public string? Descricao { get; private set; }

    /// <summary>
    /// Data e hora da ação
    /// </summary>
    public DateTime DataHora { get; private set; }

    /// <summary>
    /// IP do cliente
    /// </summary>
    public string? IpCliente { get; private set; }

    /// <summary>
    /// User Agent do cliente
    /// </summary>
    public string? UserAgent { get; private set; }

    /// <summary>
    /// Dados adicionais em JSON
    /// </summary>
    public string? DadosAdicionais { get; private set; }

    // Construtor protegido para EF Core
    protected AuditLog() { }

    /// <summary>
    /// Construtor para criação de novo log de auditoria
    /// </summary>
    public AuditLog(
        string acao,
        int? usuarioId = null,
        string? nomeUsuario = null,
        string? entidade = null,
        string? entidadeId = null,
        string? descricao = null,
        string? ipCliente = null,
        string? userAgent = null,
        string? dadosAdicionais = null)
    {
        if (string.IsNullOrWhiteSpace(acao))
            throw new ArgumentException("Ação não pode ser vazia", nameof(acao));

        Acao = acao;
        UsuarioId = usuarioId;
        NomeUsuario = nomeUsuario;
        Entidade = entidade;
        EntidadeId = entidadeId;
        Descricao = descricao;
        DataHora = DateTime.UtcNow;
        IpCliente = ipCliente;
        UserAgent = userAgent;
        DadosAdicionais = dadosAdicionais;
    }

    /// <summary>
    /// Valida se a entidade é válida
    /// </summary>
    public override bool EhValido()
    {
        return !string.IsNullOrWhiteSpace(Acao);
    }
}
