namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Entidade de Refresh Token para renovação de tokens JWT
/// </summary>
public class RefreshToken : EntityBase
{
    /// <summary>
    /// ID do usuário proprietário do token
    /// </summary>
    public int UsuarioId { get; private set; }

    /// <summary>
    /// Token de renovação
    /// </summary>
    public string Token { get; private set; }

    /// <summary>
    /// Data de criação do token
    /// </summary>
    public DateTime DataCriacao { get; private set; }

    /// <summary>
    /// Data de expiração do token
    /// </summary>
    public DateTime DataExpiracao { get; private set; }

    /// <summary>
    /// Indica se o token foi revogado
    /// </summary>
    public bool Revogado { get; private set; }

    /// <summary>
    /// Data em que o token foi revogado
    /// </summary>
    public DateTime? DataRevogacao { get; private set; }

    /// <summary>
    /// IP do cliente que criou o token
    /// </summary>
    public string? IpCliente { get; private set; }

    /// <summary>
    /// User Agent do cliente
    /// </summary>
    public string? UserAgent { get; private set; }

    /// <summary>
    /// Navegação para o usuário
    /// </summary>
    public Usuario Usuario { get; private set; } = null!;

    // Construtor protegido para EF Core
    protected RefreshToken() { }

    /// <summary>
    /// Construtor para criação de novo refresh token
    /// </summary>
    public RefreshToken(int usuarioId, string token, int expiracaoDias = 7, string? ipCliente = null, string? userAgent = null)
    {
        if (usuarioId <= 0)
            throw new ArgumentException("ID do usuário inválido", nameof(usuarioId));

        if (string.IsNullOrWhiteSpace(token))
            throw new ArgumentException("Token não pode ser vazio", nameof(token));

        if (expiracaoDias <= 0)
            throw new ArgumentException("Dias de expiração deve ser maior que zero", nameof(expiracaoDias));

        UsuarioId = usuarioId;
        Token = token;
        DataCriacao = DateTime.UtcNow;
        DataExpiracao = DateTime.UtcNow.AddDays(expiracaoDias);
        Revogado = false;
        IpCliente = ipCliente;
        UserAgent = userAgent;
    }

    /// <summary>
    /// Verifica se o token está ativo
    /// </summary>
    public bool EstaAtivo()
    {
        return !Revogado && DateTime.UtcNow < DataExpiracao;
    }

    /// <summary>
    /// Revoga o token
    /// </summary>
    public void Revogar()
    {
        if (Revogado)
            throw new InvalidOperationException("Token já foi revogado");

        Revogado = true;
        DataRevogacao = DateTime.UtcNow;
    }

    /// <summary>
    /// Valida se a entidade é válida
    /// </summary>
    public override bool EhValido()
    {
        return UsuarioId > 0 &&
               !string.IsNullOrWhiteSpace(Token) &&
               DataExpiracao > DataCriacao;
    }
}
