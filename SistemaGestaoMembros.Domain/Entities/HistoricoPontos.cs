using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Representa o histórico de movimentação de pontos de um membro
/// </summary>
public class HistoricoPontos : EntityBase
{
    /// <summary>
    /// Identificador do membro
    /// </summary>
    public int MembroId { get; private set; }

    /// <summary>
    /// Tipo de movimento (crédito, débito, etc.)
    /// </summary>
    public TipoMovimentoPonto TipoMovimento { get; private set; }

    /// <summary>
    /// Quantidade de pontos movimentados
    /// </summary>
    public int Pontos { get; private set; }

    /// <summary>
    /// Descrição da movimentação
    /// </summary>
    public string Descricao { get; private set; }

    /// <summary>
    /// Identificador da mensalidade relacionada (se aplicável)
    /// </summary>
    public int? MensalidadeId { get; private set; }

    /// <summary>
    /// Data da movimentação
    /// </summary>
    public DateTime DataMovimento { get; private set; }

    // Navigation Properties
    public virtual Membro Membro { get; private set; }
    public virtual Mensalidade? Mensalidade { get; private set; }

    /// <summary>
    /// Construtor protegido para EF Core
    /// </summary>
    protected HistoricoPontos() { }

    /// <summary>
    /// Cria um novo registro de histórico de pontos
    /// </summary>
    public HistoricoPontos(
        int membroId,
        TipoMovimentoPonto tipoMovimento,
        int pontos,
        string descricao,
        int? mensalidadeId = null)
    {
        if (membroId <= 0)
            throw new ArgumentException("MembroId inválido", nameof(membroId));

        if (pontos <= 0)
            throw new ArgumentException("Pontos deve ser maior que zero", nameof(pontos));

        if (string.IsNullOrWhiteSpace(descricao))
            throw new ArgumentNullException(nameof(descricao));

        MembroId = membroId;
        TipoMovimento = tipoMovimento;
        Pontos = pontos;
        Descricao = descricao;
        MensalidadeId = mensalidadeId;
        DataMovimento = DateTime.Now;
    }

    public override bool EhValido()
    {
        return MembroId > 0
            && Pontos > 0
            && !string.IsNullOrWhiteSpace(Descricao)
            && DataMovimento != default;
    }
}
