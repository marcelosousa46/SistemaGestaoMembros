namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Representa o relacionamento entre Membro e Plano
/// </summary>
public class MembroPlano : EntityBase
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
    /// Data de início da vigência do plano para o membro
    /// </summary>
    public DateTime DataInicio { get; private set; }

    /// <summary>
    /// Data de término da vigência do plano (null se ainda ativo)
    /// </summary>
    public DateTime? DataFim { get; private set; }

    /// <summary>
    /// Indica se é o plano ativo atual do membro
    /// </summary>
    public bool Ativo { get; private set; }

    // Navigation Properties
    public virtual Membro Membro { get; private set; }
    public virtual Plano Plano { get; private set; }

    /// <summary>
    /// Construtor protegido para EF Core
    /// </summary>
    protected MembroPlano() { }

    /// <summary>
    /// Cria um novo relacionamento Membro-Plano
    /// </summary>
    public MembroPlano(int membroId, int planoId, DateTime dataInicio)
    {
        if (membroId <= 0)
            throw new ArgumentException("MembroId inválido", nameof(membroId));

        if (planoId <= 0)
            throw new ArgumentException("PlanoId inválido", nameof(planoId));

        MembroId = membroId;
        PlanoId = planoId;
        DataInicio = dataInicio;
        Ativo = true;
    }

    /// <summary>
    /// Encerra o plano do membro
    /// </summary>
    public void Encerrar(DateTime dataFim)
    {
        if (dataFim < DataInicio)
            throw new ArgumentException("Data de fim não pode ser anterior à data de início", nameof(dataFim));

        DataFim = dataFim;
        Ativo = false;
    }

    public override bool EhValido()
    {
        return MembroId > 0
            && PlanoId > 0
            && DataInicio != default
            && (!DataFim.HasValue || DataFim >= DataInicio);
    }
}
