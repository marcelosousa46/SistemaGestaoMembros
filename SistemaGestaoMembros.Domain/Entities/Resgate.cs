using SistemaGestaoMembros.Domain.Enums;

namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Representa um resgate de recompensa por um membro
/// </summary>
public class Resgate : EntityBase
{
    /// <summary>
    /// Identificador do membro
    /// </summary>
    public int MembroId { get; private set; }

    /// <summary>
    /// Identificador da recompensa
    /// </summary>
    public int RecompensaId { get; private set; }

    /// <summary>
    /// Quantidade de pontos utilizados no resgate
    /// </summary>
    public int PontosUtilizados { get; private set; }

    /// <summary>
    /// Data do resgate
    /// </summary>
    public DateTime DataResgate { get; private set; }

    /// <summary>
    /// Status do resgate
    /// </summary>
    public StatusResgate Status { get; private set; }

    // Navigation Properties
    public virtual Membro Membro { get; private set; }
    public virtual Recompensa Recompensa { get; private set; }

    /// <summary>
    /// Construtor protegido para EF Core
    /// </summary>
    protected Resgate() { }

    /// <summary>
    /// Cria um novo resgate
    /// </summary>
    public Resgate(
        int membroId,
        int recompensaId,
        int pontosUtilizados)
    {
        if (membroId <= 0)
            throw new ArgumentException("MembroId inválido", nameof(membroId));

        if (recompensaId <= 0)
            throw new ArgumentException("RecompensaId inválido", nameof(recompensaId));

        if (pontosUtilizados <= 0)
            throw new ArgumentException("Pontos utilizados deve ser maior que zero", nameof(pontosUtilizados));

        MembroId = membroId;
        RecompensaId = recompensaId;
        PontosUtilizados = pontosUtilizados;
        DataResgate = DateTime.Now;
        Status = StatusResgate.Solicitado;
    }

    /// <summary>
    /// Aprova o resgate
    /// </summary>
    public void Aprovar()
    {
        if (Status != StatusResgate.Solicitado)
            throw new InvalidOperationException("Apenas resgates solicitados podem ser aprovados");

        Status = StatusResgate.Aprovado;
    }

    /// <summary>
    /// Conclui o resgate
    /// </summary>
    public void Concluir()
    {
        if (Status != StatusResgate.Aprovado)
            throw new InvalidOperationException("Apenas resgates aprovados podem ser concluídos");

        Status = StatusResgate.Concluido;
    }

    /// <summary>
    /// Cancela o resgate
    /// </summary>
    public void Cancelar()
    {
        if (Status == StatusResgate.Concluido)
            throw new InvalidOperationException("Não é possível cancelar um resgate concluído");

        Status = StatusResgate.Cancelado;
    }

    /// <summary>
    /// Rejeita o resgate
    /// </summary>
    public void Rejeitar()
    {
        if (Status != StatusResgate.Solicitado)
            throw new InvalidOperationException("Apenas resgates solicitados podem ser rejeitados");

        Status = StatusResgate.Rejeitado;
    }

    public override bool EhValido()
    {
        return MembroId > 0
            && RecompensaId > 0
            && PontosUtilizados > 0
            && DataResgate != default;
    }
}
