namespace SistemaGestaoMembros.Domain.ValueObjects;

/// <summary>
/// Value Object que representa um CPF válido
/// </summary>
public class Cpf
{
    /// <summary>
    /// Valor do CPF sem formatação
    /// </summary>
    public string Valor { get; private set; }

    /// <summary>
    /// Construtor privado para garantir validação
    /// </summary>
    private Cpf(string valor)
    {
        Valor = valor;
    }

    /// <summary>
    /// Cria uma instância de CPF após validação
    /// </summary>
    /// <param name="cpf">CPF a ser validado</param>
    /// <returns>Instância de Cpf se válido</returns>
    /// <exception cref="ArgumentException">Lançada quando o CPF é inválido</exception>
    public static Cpf Criar(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentException("CPF não pode ser vazio", nameof(cpf));

        var cpfLimpo = LimparCpf(cpf);

        if (!Validar(cpfLimpo))
            throw new ArgumentException("CPF inválido", nameof(cpf));

        return new Cpf(cpfLimpo);
    }

    /// <summary>
    /// Remove caracteres não numéricos do CPF
    /// </summary>
    private static string LimparCpf(string cpf)
    {
        return new string(cpf.Where(char.IsDigit).ToArray());
    }

    /// <summary>
    /// Valida o CPF de acordo com as regras da Receita Federal
    /// </summary>
    private static bool Validar(string cpf)
    {
        if (cpf.Length != 11)
            return false;

        // Verifica se todos os dígitos são iguais
        if (cpf.Distinct().Count() == 1)
            return false;

        // Valida primeiro dígito verificador
        var soma = 0;
        for (int i = 0; i < 9; i++)
            soma += int.Parse(cpf[i].ToString()) * (10 - i);

        var resto = soma % 11;
        var digitoVerificador1 = resto < 2 ? 0 : 11 - resto;

        if (int.Parse(cpf[9].ToString()) != digitoVerificador1)
            return false;

        // Valida segundo dígito verificador
        soma = 0;
        for (int i = 0; i < 10; i++)
            soma += int.Parse(cpf[i].ToString()) * (11 - i);

        resto = soma % 11;
        var digitoVerificador2 = resto < 2 ? 0 : 11 - resto;

        return int.Parse(cpf[10].ToString()) == digitoVerificador2;
    }

    /// <summary>
    /// Retorna o CPF formatado (XXX.XXX.XXX-XX)
    /// </summary>
    public string ObterFormatado()
    {
        return $"{Valor.Substring(0, 3)}.{Valor.Substring(3, 3)}.{Valor.Substring(6, 3)}-{Valor.Substring(9, 2)}";
    }

    public override string ToString() => Valor;

    public override bool Equals(object? obj)
    {
        if (obj is not Cpf outroCpf)
            return false;

        return Valor == outroCpf.Valor;
    }

    public override int GetHashCode() => Valor.GetHashCode();

    public static implicit operator string(Cpf cpf) => cpf.Valor;
}
