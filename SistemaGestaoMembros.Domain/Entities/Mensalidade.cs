using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Representa uma mensalidade de um membro
/// </summary>
public class Mensalidade : EntityBase
{
    /// <summary>
    /// Identificador do membro
    /// </summary>
    public int MembroId { get; private set; }

    /// <summary>
    /// Identificador do plano
    /// </summary>
    public int PlanoId { get; private set; }

    /// <summary>
    /// Competência da mensalidade (MM/YYYY)
    /// </summary>
    public string Competencia { get; private set; }

    /// <summary>
    /// Data de vencimento da mensalidade
    /// </summary>
    public DateTime DataVencimento { get; private set; }

    /// <summary>
    /// Valor original da mensalidade (sem descontos, multas ou juros)
    /// </summary>
    public decimal ValorOriginal { get; private set; }

    /// <summary>
    /// Valor do desconto aplicado
    /// </summary>
    public decimal ValorDesconto { get; private set; }

    /// <summary>
    /// Valor da multa por atraso
    /// </summary>
    public decimal ValorMulta { get; private set; }

    /// <summary>
    /// Valor dos juros por atraso
    /// </summary>
    public decimal ValorJuros { get; private set; }

    /// <summary>
    /// Valor total da mensalidade (Original - Desconto + Multa + Juros)
    /// </summary>
    public decimal ValorTotal { get; private set; }

    /// <summary>
    /// Valor efetivamente pago
    /// </summary>
    public decimal ValorPago { get; private set; }

    /// <summary>
    /// Data do pagamento
    /// </summary>
    public DateTime? DataPagamento { get; private set; }

    /// <summary>
    /// Forma de pagamento utilizada
    /// </summary>
    public FormaPagamento? FormaPagamento { get; private set; }

    /// <summary>
    /// Status atual da mensalidade
    /// </summary>
    public StatusMensalidade Status { get; private set; }

    /// <summary>
    /// Número do recibo gerado (se houver)
    /// </summary>
    public string? NumeroRecibo { get; private set; }

    // Navigation Properties
    public virtual Membro Membro { get; private set; }
    public virtual Plano Plano { get; private set; }
    public virtual ICollection<ReciboItem> RecibosItens { get; private set; }

    /// <summary>
    /// Construtor protegido para EF Core
    /// </summary>
    protected Mensalidade()
    {
        RecibosItens = new List<ReciboItem>();
    }

    /// <summary>
    /// Cria uma nova mensalidade
    /// </summary>
    public Mensalidade(
        int membroId,
        int planoId,
        string competencia,
        DateTime dataVencimento,
        decimal valorOriginal)
    {
        if (membroId <= 0)
            throw new ArgumentException("MembroId inválido", nameof(membroId));

        if (planoId <= 0)
            throw new ArgumentException("PlanoId inválido", nameof(planoId));

        if (string.IsNullOrWhiteSpace(competencia))
            throw new ArgumentNullException(nameof(competencia));

        if (valorOriginal <= 0)
            throw new ArgumentException("Valor original deve ser maior que zero", nameof(valorOriginal));

        MembroId = membroId;
        PlanoId = planoId;
        Competencia = competencia;
        DataVencimento = dataVencimento;
        ValorOriginal = valorOriginal;
        ValorDesconto = 0;
        ValorMulta = 0;
        ValorJuros = 0;
        ValorTotal = valorOriginal;
        ValorPago = 0;
        Status = StatusMensalidade.Pendente;

        RecibosItens = new List<ReciboItem>();
    }

    /// <summary>
    /// Aplica um desconto à mensalidade
    /// </summary>
    public void AplicarDesconto(decimal valorDesconto)
    {
        if (valorDesconto < 0)
            throw new ArgumentException("Valor do desconto não pode ser negativo", nameof(valorDesconto));

        if (valorDesconto > ValorOriginal)
            throw new ArgumentException("Desconto não pode ser maior que o valor original", nameof(valorDesconto));

        ValorDesconto = valorDesconto;
        RecalcularValorTotal();
    }

    /// <summary>
    /// Aplica multa e juros por atraso
    /// </summary>
    public void AplicarMultaEJuros(decimal valorMulta, decimal valorJuros)
    {
        if (valorMulta < 0)
            throw new ArgumentException("Valor da multa não pode ser negativo", nameof(valorMulta));

        if (valorJuros < 0)
            throw new ArgumentException("Valor dos juros não pode ser negativo", nameof(valorJuros));

        ValorMulta = valorMulta;
        ValorJuros = valorJuros;
        RecalcularValorTotal();
    }

    /// <summary>
    /// Recalcula o valor total da mensalidade
    /// </summary>
    private void RecalcularValorTotal()
    {
        ValorTotal = ValorOriginal - ValorDesconto + ValorMulta + ValorJuros;
    }

    /// <summary>
    /// Registra o pagamento da mensalidade
    /// </summary>
    public void RegistrarPagamento(
        decimal valorPago,
        FormaPagamento formaPagamento,
        DateTime dataPagamento,
        string? numeroRecibo = null)
    {
        if (valorPago <= 0)
            throw new ArgumentException("Valor pago deve ser maior que zero", nameof(valorPago));

        ValorPago = valorPago;
        FormaPagamento = formaPagamento;
        DataPagamento = dataPagamento;
        NumeroRecibo = numeroRecibo;

        Status = valorPago >= ValorTotal
            ? StatusMensalidade.Paga
            : StatusMensalidade.PagamentoParcial;
    }

    /// <summary>
    /// Marca a mensalidade como vencida
    /// </summary>
    public void MarcarComoVencida()
    {
        if (Status == StatusMensalidade.Pendente && DateTime.Now > DataVencimento)
        {
            Status = StatusMensalidade.Vencida;
        }
    }

    /// <summary>
    /// Cancela a mensalidade
    /// </summary>
    public void Cancelar()
    {
        Status = StatusMensalidade.Cancelada;
    }

    public override bool EhValido()
    {
        return MembroId > 0
            && PlanoId > 0
            && !string.IsNullOrWhiteSpace(Competencia)
            && DataVencimento != default
            && ValorOriginal > 0
            && ValorTotal >= 0;
    }
}
