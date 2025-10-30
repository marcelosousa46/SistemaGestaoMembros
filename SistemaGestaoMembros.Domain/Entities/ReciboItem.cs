namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Representa um item de um recibo
/// </summary>
public class ReciboItem : EntityBase
{
    /// <summary>
    /// Identificador do recibo
    /// </summary>
    public int ReciboId { get; private set; }

    /// <summary>
    /// Identificador da mensalidade (se aplicável)
    /// </summary>
    public int? MensalidadeId { get; private set; }

    /// <summary>
    /// Descrição do item
    /// </summary>
    public string Descricao { get; private set; }

    /// <summary>
    /// Valor do item
    /// </summary>
    public decimal Valor { get; private set; }

    // Navigation Properties
    public virtual Recibo Recibo { get; private set; }
    public virtual Mensalidade? Mensalidade { get; private set; }

    /// <summary>
    /// Construtor protegido para EF Core
    /// </summary>
    protected ReciboItem() { }

    /// <summary>
    /// Cria um novo item de recibo
    /// </summary>
    public ReciboItem(
        int reciboId,
        string descricao,
        decimal valor,
        int? mensalidadeId = null)
    {
        if (reciboId <= 0)
            throw new ArgumentException("ReciboId inválido", nameof(reciboId));

        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentNullException(nameof(descricao));

        if (valor <= 0)
            throw new ArgumentException("Valor deve ser maior que zero", nameof(valor));

        ReciboId = reciboId;
        MensalidadeId = mensalidadeId;
        Descricao = descricao;
        Valor = valor;
    }

    public override bool EhValido()
    {
        return ReciboId > 0
            && !string.IsNullOrWhiteSpace(Descricao)
            && Valor > 0;
    }
}
