namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Representa o programa de fidelidade de um membro
/// </summary>
public class ProgramaFidelidade : EntityBase
{
    /// <summary>
    /// Identificador do membro
    /// </summary>
    public int MembroId { get; private set; }

    /// <summary>
    /// Pontos disponíveis atualmente
    /// </summary>
    public int PontosAtuais { get; private set; }

    /// <summary>
    /// Total de pontos acumulados ao longo do tempo
    /// </summary>
    public int PontosTotaisAcumulados { get; private set; }

    // Navigation Properties
    public virtual Membro Membro { get; private set; }

    /// <summary>
    /// Construtor protegido para EF Core
    /// </summary>
    protected ProgramaFidelidade() { }

    /// <summary>
    /// Cria um novo programa de fidelidade para um membro
    /// </summary>
    public ProgramaFidelidade(int membroId)
    {
        if (membroId <= 0)
            throw new ArgumentException("MembroId inválido", nameof(membroId));

        MembroId = membroId;
        PontosAtuais = 0;
        PontosTotaisAcumulados = 0;
    }

    /// <summary>
    /// Adiciona pontos ao programa de fidelidade
    /// </summary>
    public void AdicionarPontos(int pontos)
    {
        if (pontos <= 0)
            throw new ArgumentException("Quantidade de pontos deve ser maior que zero", nameof(pontos));

        PontosAtuais += pontos;
        PontosTotaisAcumulados += pontos;
    }

    /// <summary>
    /// Remove pontos do programa de fidelidade
    /// </summary>
    public void RemoverPontos(int pontos)
    {
        if (pontos <= 0)
            throw new ArgumentException("Quantidade de pontos deve ser maior que zero", nameof(pontos));

        if (pontos > PontosAtuais)
            throw new InvalidOperationException("Pontos insuficientes para a operação");

        PontosAtuais -= pontos;
    }

    /// <summary>
    /// Verifica se o membro possui pontos suficientes
    /// </summary>
    public bool TemPontosSuficientes(int pontosNecessarios)
    {
        return PontosAtuais >= pontosNecessarios;
    }

    public override bool EhValido()
    {
        return MembroId > 0
            && PontosAtuais >= 0
            && PontosTotaisAcumulados >= 0
            && PontosTotaisAcumulados >= PontosAtuais;
    }
}
