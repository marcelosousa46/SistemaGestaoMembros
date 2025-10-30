using SistemaGestaoMembros.Domain.Enums;
using SistemaGestaoMembros.Domain.ValueObjects;

namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Representa um membro do sistema
/// </summary>
public class Membro : EntityBase
{
    /// <summary>
    /// Código único do membro no sistema
    /// </summary>
    public string Codigo { get; private set; }

    /// <summary>
    /// Nome completo do membro
    /// </summary>
    public string Nome { get; private set; }

    /// <summary>
    /// CPF do membro
    /// </summary>
    public Cpf CPF { get; private set; }

    /// <summary>
    /// RG do membro
    /// </summary>
    public string RG { get; private set; }

    /// <summary>
    /// Data de nascimento do membro
    /// </summary>
    public DateTime DataNascimento { get; private set; }

    /// <summary>
    /// E-mail do membro
    /// </summary>
    public Email Email { get; private set; }

    /// <summary>
    /// Telefone fixo do membro
    /// </summary>
    public string? Telefone { get; private set; }

    /// <summary>
    /// Celular do membro
    /// </summary>
    public string Celular { get; private set; }

    /// <summary>
    /// Logradouro (rua, avenida, etc.)
    /// </summary>
    public string Logradouro { get; private set; }

    /// <summary>
    /// Número do endereço
    /// </summary>
    public string Numero { get; private set; }

    /// <summary>
    /// Complemento do endereço
    /// </summary>
    public string? Complemento { get; private set; }

    /// <summary>
    /// Bairro
    /// </summary>
    public string Bairro { get; private set; }

    /// <summary>
    /// Cidade
    /// </summary>
    public string Cidade { get; private set; }

    /// <summary>
    /// Estado (UF)
    /// </summary>
    public string Estado { get; private set; }

    /// <summary>
    /// CEP
    /// </summary>
    public string CEP { get; private set; }

    /// <summary>
    /// Status atual do membro
    /// </summary>
    public StatusMembro Status { get; private set; }

    /// <summary>
    /// Data de cadastro do membro no sistema
    /// </summary>
    public DateTime DataCadastro { get; private set; }

    /// <summary>
    /// Observações adicionais sobre o membro
    /// </summary>
    public string? Observacoes { get; private set; }

    // Navigation Properties
    public virtual ICollection<MembroPlano> MembrosPlanos { get; private set; }
    public virtual ICollection<Mensalidade> Mensalidades { get; private set; }
    public virtual ICollection<Recibo> Recibos { get; private set; }
    public virtual ProgramaFidelidade? ProgramaFidelidade { get; private set; }
    public virtual ICollection<HistoricoPontos> HistoricosPontos { get; private set; }
    public virtual ICollection<Resgate> Resgates { get; private set; }

    /// <summary>
    /// Construtor protegido para EF Core
    /// </summary>
    protected Membro()
    {
        MembrosPlanos = new List<MembroPlano>();
        Mensalidades = new List<Mensalidade>();
        Recibos = new List<Recibo>();
        HistoricosPontos = new List<HistoricoPontos>();
        Resgates = new List<Resgate>();
    }

    /// <summary>
    /// Cria um novo membro
    /// </summary>
    public Membro(
        string codigo,
        string nome,
        Cpf cpf,
        string rg,
        DateTime dataNascimento,
        Email email,
        string celular,
        string logradouro,
        string numero,
        string bairro,
        string cidade,
        string estado,
        string cep,
        string? telefone = null,
        string? complemento = null,
        string? observacoes = null)
    {
        Codigo = codigo ?? throw new ArgumentNullException(nameof(codigo));
        Nome = nome ?? throw new ArgumentNullException(nameof(nome));
        CPF = cpf ?? throw new ArgumentNullException(nameof(cpf));
        RG = rg ?? throw new ArgumentNullException(nameof(rg));
        DataNascimento = dataNascimento;
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Telefone = telefone;
        Celular = celular ?? throw new ArgumentNullException(nameof(celular));
        Logradouro = logradouro ?? throw new ArgumentNullException(nameof(logradouro));
        Numero = numero ?? throw new ArgumentNullException(nameof(numero));
        Complemento = complemento;
        Bairro = bairro ?? throw new ArgumentNullException(nameof(bairro));
        Cidade = cidade ?? throw new ArgumentNullException(nameof(cidade));
        Estado = estado ?? throw new ArgumentNullException(nameof(estado));
        CEP = cep ?? throw new ArgumentNullException(nameof(cep));
        Observacoes = observacoes;
        Status = StatusMembro.Ativo;
        DataCadastro = DateTime.Now;

        MembrosPlanos = new List<MembroPlano>();
        Mensalidades = new List<Mensalidade>();
        Recibos = new List<Recibo>();
        HistoricosPontos = new List<HistoricoPontos>();
        Resgates = new List<Resgate>();
    }

    /// <summary>
    /// Atualiza os dados do membro
    /// </summary>
    public void Atualizar(
        string nome,
        string rg,
        DateTime dataNascimento,
        Email email,
        string celular,
        string logradouro,
        string numero,
        string bairro,
        string cidade,
        string estado,
        string cep,
        string? telefone = null,
        string? complemento = null,
        string? observacoes = null)
    {
        Nome = nome ?? throw new ArgumentNullException(nameof(nome));
        RG = rg ?? throw new ArgumentNullException(nameof(rg));
        DataNascimento = dataNascimento;
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Telefone = telefone;
        Celular = celular ?? throw new ArgumentNullException(nameof(celular));
        Logradouro = logradouro ?? throw new ArgumentNullException(nameof(logradouro));
        Numero = numero ?? throw new ArgumentNullException(nameof(numero));
        Complemento = complemento;
        Bairro = bairro ?? throw new ArgumentNullException(nameof(bairro));
        Cidade = cidade ?? throw new ArgumentNullException(nameof(cidade));
        Estado = estado ?? throw new ArgumentNullException(nameof(estado));
        CEP = cep ?? throw new ArgumentNullException(nameof(cep));
        Observacoes = observacoes;
    }

    /// <summary>
    /// Altera o status do membro
    /// </summary>
    public void AlterarStatus(StatusMembro novoStatus)
    {
        Status = novoStatus;
    }

    /// <summary>
    /// Ativa o membro
    /// </summary>
    public void Ativar() => Status = StatusMembro.Ativo;

    /// <summary>
    /// Inativa o membro
    /// </summary>
    public void Inativar() => Status = StatusMembro.Inativo;

    /// <summary>
    /// Suspende o membro
    /// </summary>
    public void Suspender() => Status = StatusMembro.Suspenso;

    /// <summary>
    /// Bloqueia o membro
    /// </summary>
    public void Bloquear() => Status = StatusMembro.Bloqueado;

    public override bool EhValido()
    {
        return !string.IsNullOrWhiteSpace(Codigo)
            && !string.IsNullOrWhiteSpace(Nome)
            && CPF != null
            && !string.IsNullOrWhiteSpace(RG)
            && DataNascimento < DateTime.Now
            && Email != null
            && !string.IsNullOrWhiteSpace(Celular);
    }
}
