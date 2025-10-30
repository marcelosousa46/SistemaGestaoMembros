using FluentValidation;
using SistemaGestaoMembros.Application.DTOs.Membro;

namespace SistemaGestaoMembros.Application.Validators;

/// <summary>
/// Validador para criação de membro
/// </summary>
public class CriarMembroValidator : AbstractValidator<CriarMembroRequest>
{
    public CriarMembroValidator()
    {
        RuleFor(x => x.Codigo)
            .NotEmpty().WithMessage("Código é obrigatório")
            .MaximumLength(20).WithMessage("Código deve ter no máximo 20 caracteres");

        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MaximumLength(200).WithMessage("Nome deve ter no máximo 200 caracteres");

        RuleFor(x => x.CPF)
            .NotEmpty().WithMessage("CPF é obrigatório")
            .Must(ValidarCpf).WithMessage("CPF inválido");

        RuleFor(x => x.RG)
            .NotEmpty().WithMessage("RG é obrigatório")
            .MaximumLength(20).WithMessage("RG deve ter no máximo 20 caracteres");

        RuleFor(x => x.DataNascimento)
            .NotEmpty().WithMessage("Data de nascimento é obrigatória")
            .LessThan(DateTime.Now).WithMessage("Data de nascimento deve ser anterior à data atual")
            .GreaterThan(DateTime.Now.AddYears(-120)).WithMessage("Data de nascimento inválida");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-mail é obrigatório")
            .EmailAddress().WithMessage("E-mail inválido")
            .MaximumLength(200).WithMessage("E-mail deve ter no máximo 200 caracteres");

        RuleFor(x => x.Celular)
            .NotEmpty().WithMessage("Celular é obrigatório")
            .MaximumLength(20).WithMessage("Celular deve ter no máximo 20 caracteres");

        RuleFor(x => x.Logradouro)
            .NotEmpty().WithMessage("Logradouro é obrigatório")
            .MaximumLength(200).WithMessage("Logradouro deve ter no máximo 200 caracteres");

        RuleFor(x => x.Numero)
            .NotEmpty().WithMessage("Número é obrigatório")
            .MaximumLength(10).WithMessage("Número deve ter no máximo 10 caracteres");

        RuleFor(x => x.Bairro)
            .NotEmpty().WithMessage("Bairro é obrigatório")
            .MaximumLength(100).WithMessage("Bairro deve ter no máximo 100 caracteres");

        RuleFor(x => x.Cidade)
            .NotEmpty().WithMessage("Cidade é obrigatória")
            .MaximumLength(100).WithMessage("Cidade deve ter no máximo 100 caracteres");

        RuleFor(x => x.Estado)
            .NotEmpty().WithMessage("Estado é obrigatório")
            .Length(2).WithMessage("Estado deve ter 2 caracteres (UF)");

        RuleFor(x => x.CEP)
            .NotEmpty().WithMessage("CEP é obrigatório")
            .MaximumLength(10).WithMessage("CEP deve ter no máximo 10 caracteres");
    }

    private bool ValidarCpf(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return false;

        var cpfLimpo = new string(cpf.Where(char.IsDigit).ToArray());

        if (cpfLimpo.Length != 11)
            return false;

        if (cpfLimpo.Distinct().Count() == 1)
            return false;

        // Validação do primeiro dígito verificador
        var soma = 0;
        for (int i = 0; i < 9; i++)
            soma += int.Parse(cpfLimpo[i].ToString()) * (10 - i);

        var resto = soma % 11;
        var digitoVerificador1 = resto < 2 ? 0 : 11 - resto;

        if (int.Parse(cpfLimpo[9].ToString()) != digitoVerificador1)
            return false;

        // Validação do segundo dígito verificador
        soma = 0;
        for (int i = 0; i < 10; i++)
            soma += int.Parse(cpfLimpo[i].ToString()) * (11 - i);

        resto = soma % 11;
        var digitoVerificador2 = resto < 2 ? 0 : 11 - resto;

        return int.Parse(cpfLimpo[10].ToString()) == digitoVerificador2;
    }
}
