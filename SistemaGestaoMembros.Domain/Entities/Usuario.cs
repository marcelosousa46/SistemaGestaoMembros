using SistemaGestaoMembros.Domain.ValueObjects;

namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Entidade de usuário do sistema
/// </summary>
public class Usuario : EntityBase
{

    /// <summary>
    /// Nome completo do usuário
    /// </summary>
    public string Nome { get; private set; }

    /// <summary>
    /// Email do usuário (usado como username)
    /// </summary>
    public Email Email { get; private set; }

    /// <summary>
    /// Hash da senha do usuário
    /// </summary>
    public string SenhaHash { get; private set; }

    /// <summary>
    /// Indica se o usuário está ativo
    /// </summary>
    public bool Ativo { get; private set; }

    /// <summary>
    /// Data de criação do usuário
    /// </summary>
    public DateTime DataCriacao { get; private set; }

    /// <summary>
    /// Data da última atualização
    /// </summary>
    public DateTime? DataAtualizacao { get; private set; }

    /// <summary>
    /// Data do último login
    /// </summary>
    public DateTime? DataUltimoLogin { get; private set; }

    /// <summary>
    /// Roles/Perfis do usuário (separados por vírgula)
    /// </summary>
    public string Roles { get; private set; }

    /// <summary>
    /// Token de reset de senha
    /// </summary>
    public string? ResetToken { get; private set; }

    /// <summary>
    /// Data de expiração do token de reset
    /// </summary>
    public DateTime? ResetTokenExpiracao { get; private set; }

    /// <summary>
    /// Coleção de refresh tokens
    /// </summary>
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = new List<RefreshToken>();

    // Construtor protegido para EF Core
    protected Usuario() { }

    /// <summary>
    /// Construtor para criação de novo usuário
    /// </summary>
    public Usuario(string nome, Email email, string senhaHash, string roles = "User")
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome não pode ser vazio", nameof(nome));

        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new ArgumentException("Senha hash não pode ser vazio", nameof(senhaHash));

        if (string.IsNullOrWhiteSpace(roles))
            throw new ArgumentException("Roles não pode ser vazio", nameof(roles));

        Nome = nome;
        Email = email ?? throw new ArgumentNullException(nameof(email));
        SenhaHash = senhaHash;
        Roles = roles;
        Ativo = true;
        DataCriacao = DateTime.Now;
    }

    /// <summary>
    /// Atualiza os dados do usuário
    /// </summary>
    public void Atualizar(string nome, Email? email = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome não pode ser vazio", nameof(nome));

        Nome = nome;
        if (email != null)
            Email = email;

        DataAtualizacao = DateTime.Now;
    }

    /// <summary>
    /// Atualiza a senha do usuário
    /// </summary>
    public void AtualizarSenha(string novaSenhaHash)
    {
        if (string.IsNullOrWhiteSpace(novaSenhaHash))
            throw new ArgumentException("Senha hash não pode ser vazio", nameof(novaSenhaHash));

        SenhaHash = novaSenhaHash;
        DataAtualizacao = DateTime.Now;
    }

    /// <summary>
    /// Registra o último login do usuário
    /// </summary>
    public void RegistrarLogin()
    {
        DataUltimoLogin = DateTime.Now;
    }

    /// <summary>
    /// Ativa o usuário
    /// </summary>
    public void Ativar()
    {
        Ativo = true;
        DataAtualizacao = DateTime.Now;
    }

    /// <summary>
    /// Desativa o usuário
    /// </summary>
    public void Desativar()
    {
        Ativo = false;
        DataAtualizacao = DateTime.Now;
    }

    /// <summary>
    /// Atualiza as roles do usuário
    /// </summary>
    public void AtualizarRoles(string roles)
    {
        if (string.IsNullOrWhiteSpace(roles))
            throw new ArgumentException("Roles não pode ser vazio", nameof(roles));

        Roles = roles;
        DataAtualizacao = DateTime.Now;
    }

    /// <summary>
    /// Obtém as roles como lista
    /// </summary>
    public List<string> ObterRoles()
    {
        return Roles.Split(',', StringSplitOptions.RemoveEmptyEntries)
                   .Select(r => r.Trim())
                   .ToList();
    }

    /// <summary>
    /// Verifica se o usuário possui uma role específica
    /// </summary>
    public bool PossuiRole(string role)
    {
        return ObterRoles().Contains(role, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Gera um token de reset de senha
    /// </summary>
    public void GerarTokenReset(int expiracaoHoras = 1)
    {
        ResetToken = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
        ResetTokenExpiracao = DateTime.UtcNow.AddHours(expiracaoHoras);
        DataAtualizacao = DateTime.Now;
    }

    /// <summary>
    /// Valida o token de reset de senha
    /// </summary>
    public bool ValidarTokenReset(string token)
    {
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(ResetToken))
            return false;

        if (ResetToken != token)
            return false;

        if (!ResetTokenExpiracao.HasValue || DateTime.UtcNow > ResetTokenExpiracao.Value)
            return false;

        return true;
    }

    /// <summary>
    /// Limpa o token de reset após uso
    /// </summary>
    public void LimparTokenReset()
    {
        ResetToken = null;
        ResetTokenExpiracao = null;
        DataAtualizacao = DateTime.Now;
    }

    /// <summary>
    /// Valida se a entidade é válida
    /// </summary>
    public override bool EhValido()
    {
        return !string.IsNullOrWhiteSpace(Nome) &&
               Email != null &&
               !string.IsNullOrWhiteSpace(SenhaHash) &&
               !string.IsNullOrWhiteSpace(Roles);
    }
}
