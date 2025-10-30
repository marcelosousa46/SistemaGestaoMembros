namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Representa um plano de pagamento disponível para os membros
/// </summary>
public class Plano : EntityBase
{
    /// <summary>
    /// Nome do plano
    /// </summary>
    public string Nome { get; private set; }

    /// <summary>
    /// Descrição detalhada do plano
    /// </summary>
    public string Descricao { get; private set; }

    /// <summary>
    /// Valor mensal do plano
    /// </summary>
    public decimal ValorMensal { get; private set; }

    /// <summary>
    /// Dia do mês para vencimento das mensalidades
    /// </summary>
    public int DiaVencimento { get; private set; }

    /// <summary>
    /// Indica se o plano está ativo
    /// </summary>
    public bool Ativo { get; private set; }

    /// <summary>
    /// Indica se o plano permite desconto
    /// </summary>
    public bool PermiteDesconto { get; private set; }

    /// <summary>
    /// Percentual máximo de desconto permitido
    /// </summary>
    public decimal DescontoMaximo { get; private set; }

    /// <summary>
    /// Multiplicador de pontos para o programa de fidelidade
    /// </summary>
    public decimal MultiplicadorPontos { get; private set; }

    // Navigation Properties
    public virtual ICollection<MembroPlano> MembrosPlanos { get; private set; }
    public virtual ICollection<Mensalidade> Mensalidades { get; private set; }

    /// <summary>
    /// Construtor protegido para EF Core
    /// </summary>
    protected Plano()
    {
        MembrosPlanos = new List<MembroPlano>();
        Mensalidades = new List<Mensalidade>();
    }

    /// <summary>
    /// Cria um novo plano
    /// </summary>
    public Plano(
        string nome,
        string descricao,
        decimal valorMensal,
        int diaVencimento,
        bool permiteDesconto = true,
        decimal descontoMaximo = 0,
        decimal multiplicadorPontos = 1)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentNullException(nameof(nome));

        if (valorMensal <= 0)
            throw new ArgumentException("Valor mensal deve ser maior que zero", nameof(valorMensal));

        if (diaVencimento < 1 || diaVencimento > 28)
            throw new ArgumentException("Dia de vencimento deve estar entre 1 e 28", nameof(diaVencimento));

        if (descontoMaximo < 0 || descontoMaximo > 100)
            throw new ArgumentException("Desconto máximo deve estar entre 0 e 100", nameof(descontoMaximo));

        if (multiplicadorPontos < 0)
            throw new ArgumentException("Multiplicador de pontos não pode ser negativo", nameof(multiplicadorPontos));

        Nome = nome;
        Descricao = descricao ?? string.Empty;
        ValorMensal = valorMensal;
        DiaVencimento = diaVencimento;
        PermiteDesconto = permiteDesconto;
        DescontoMaximo = descontoMaximo;
        MultiplicadorPontos = multiplicadorPontos;
        Ativo = true;

        MembrosPlanos = new List<MembroPlano>();
        Mensalidades = new List<Mensalidade>();
    }

    /// <summary>
    /// Atualiza os dados do plano
    /// </summary>
    public void Atualizar(
        string nome,
        string descricao,
        decimal valorMensal,
        int diaVencimento,
        bool permiteDesconto,
        decimal descontoMaximo,
        decimal multiplicadorPontos)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentNullException(nameof(nome));

        if (valorMensal <= 0)
            throw new ArgumentException("Valor mensal deve ser maior que zero", nameof(valorMensal));

        if (diaVencimento < 1 || diaVencimento > 28)
            throw new ArgumentException("Dia de vencimento deve estar entre 1 e 28", nameof(diaVencimento));

        Nome = nome;
        Descricao = descricao;
        ValorMensal = valorMensal;
        DiaVencimento = diaVencimento;
        PermiteDesconto = permiteDesconto;
        DescontoMaximo = descontoMaximo;
        MultiplicadorPontos = multiplicadorPontos;
    }

    /// <summary>
    /// Ativa o plano
    /// </summary>
    public void Ativar() => Ativo = true;

    /// <summary>
    /// Desativa o plano
    /// </summary>
    public void Desativar() => Ativo = false;

    public override bool EhValido()
    {
        return !string.IsNullOrWhiteSpace(Nome)
            && ValorMensal > 0
            && DiaVencimento >= 1
            && DiaVencimento <= 28;
    }
}
