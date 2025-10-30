using System.Text.RegularExpressions;

namespace SistemaGestaoMembros.Domain.ValueObjects;

/// <summary>
/// Value Object que representa um e-mail válido
/// </summary>
public class Email
{
    /// <summary>
    /// Valor do e-mail
    /// </summary>
    public string Valor { get; private set; }

    private static readonly Regex EmailRegex = new Regex(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>
    /// Construtor privado para garantir validação
    /// </summary>
    private Email(string valor)
    {
        Valor = valor.ToLowerInvariant();
    }

    /// <summary>
    /// Cria uma instância de Email após validação
    /// </summary>
    /// <param name="email">E-mail a ser validado</param>
    /// <returns>Instância de Email se válido</returns>
    /// <exception cref="ArgumentException">Lançada quando o e-mail é inválido</exception>
    public static Email Criar(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("E-mail não pode ser vazio", nameof(email));

        var emailLimpo = email.Trim();

        if (!Validar(emailLimpo))
            throw new ArgumentException("E-mail inválido", nameof(email));

        return new Email(emailLimpo);
    }

    /// <summary>
    /// Valida o formato do e-mail
    /// </summary>
    private static bool Validar(string email)
    {
        if (email.Length > 254)
            return false;

        return EmailRegex.IsMatch(email);
    }

    public override string ToString() => Valor;

    public override bool Equals(object? obj)
    {
        if (obj is not Email outroEmail)
            return false;

        return Valor == outroEmail.Valor;
    }

    public override int GetHashCode() => Valor.GetHashCode();

    public static implicit operator string(Email email) => email.Valor;
}
