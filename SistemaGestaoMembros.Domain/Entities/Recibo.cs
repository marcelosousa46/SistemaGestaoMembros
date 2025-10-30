using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Representa um recibo de pagamento
/// </summary>
public class Recibo : EntityBase
{
    /// <summary>
    /// Número único do recibo
    /// </summary>
    public string Numero { get; private set; }

    /// <summary>
    /// Identificador do membro
    /// </summary>
    public int MembroId { get; private set; }

    /// <summary>
    /// Data de emissão do recibo
    /// </summary>
    public DateTime DataEmissao { get; private set; }

    /// <summary>
    /// Valor total do recibo
    /// </summary>
    public decimal ValorTotal { get; private set; }

    /// <summary>
    /// Forma de pagamento utilizada
    /// </summary>
    public FormaPagamento FormaPagamento { get; private set; }

    /// <summary>
    /// Descrição geral do recibo
    /// </summary>
    public string Descricao { get; private set; }

    /// <summary>
    /// Status do recibo
    /// </summary>
    public StatusRecibo Status { get; private set; }

    // Navigation Properties
    public virtual Membro Membro { get; private set; }
    public virtual ICollection<ReciboItem> Itens { get; private set; }

    /// <summary>
    /// Construtor protegido para EF Core
    /// </summary>
    protected Recibo()
    {
        Itens = new List<ReciboItem>();
    }

    /// <summary>
    /// Cria um novo recibo
    /// </summary>
    public Recibo(
        string numero,
        int membroId,
        decimal valorTotal,
        FormaPagamento formaPagamento,
        string descricao)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ArgumentNullException(nameof(numero));

        if (membroId <= 0)
            throw new ArgumentException("MembroId inválido", nameof(membroId));

        if (valorTotal <= 0)
            throw new ArgumentException("Valor total deve ser maior que zero", nameof(valorTotal));

        Numero = numero;
        MembroId = membroId;
        DataEmissao = DateTime.Now;
        ValorTotal = valorTotal;
        FormaPagamento = formaPagamento;
        Descricao = descricao ?? string.Empty;
        Status = StatusRecibo.Emitido;

        Itens = new List<ReciboItem>();
    }

    /// <summary>
    /// Adiciona um item ao recibo
    /// </summary>
    public void AdicionarItem(ReciboItem item)
    {
        if (item == null)
            throw new ArgumentNullException(nameof(item));

        Itens.Add(item);
    }

    /// <summary>
    /// Cancela o recibo
    /// </summary>
    public void Cancelar()
    {
        if (Status == StatusRecibo.Estornado)
            throw new InvalidOperationException("Não é possível cancelar um recibo estornado");

        Status = StatusRecibo.Cancelado;
    }

    /// <summary>
    /// Estorna o recibo
    /// </summary>
    public void Estornar()
    {
        if (Status == StatusRecibo.Cancelado)
            throw new InvalidOperationException("Não é possível estornar um recibo cancelado");

        Status = StatusRecibo.Estornado;
    }

    public override bool EhValido()
    {
        return !string.IsNullOrWhiteSpace(Numero)
            && MembroId > 0
            && DataEmissao != default
            && ValorTotal > 0;
    }
}
