namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Representa uma recompensa disponível no programa de fidelidade
/// </summary>
public class Recompensa : EntityBase
{
    /// <summary>
    /// Nome da recompensa
    /// </summary>
    public string Nome { get; private set; }

    /// <summary>
    /// Descrição detalhada da recompensa
    /// </summary>
    public string Descricao { get; private set; }

    /// <summary>
    /// Quantidade de pontos necessários para resgatar
    /// </summary>
    public int PontosNecessarios { get; private set; }

    /// <summary>
    /// Indica se a recompensa está ativa
    /// </summary>
    public bool Ativo { get; private set; }

    /// <summary>
    /// Quantidade disponível em estoque (null = ilimitado)
    /// </summary>
    public int? QuantidadeDisponivel { get; private set; }

    // Navigation Properties
    public virtual ICollection<Resgate> Resgates { get; private set; }

    /// <summary>
    /// Construtor protegido para EF Core
    /// </summary>
    protected Recompensa()
    {
        Resgates = new List<Resgate>();
    }

    /// <summary>
    /// Cria uma nova recompensa
    /// </summary>
    public Recompensa(
        string nome,
        string descricao,
        int pontosNecessarios,
        int? quantidadeDisponivel = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentNullException(nameof(nome));

        if (pontosNecessarios <= 0)
            throw new ArgumentException("Pontos necessários deve ser maior que zero", nameof(pontosNecessarios));

        if (quantidadeDisponivel.HasValue && quantidadeDisponivel.Value < 0)
            throw new ArgumentException("Quantidade disponível não pode ser negativa", nameof(quantidadeDisponivel));

        Nome = nome;
        Descricao = descricao ?? string.Empty;
        PontosNecessarios = pontosNecessarios;
        QuantidadeDisponivel = quantidadeDisponivel;
        Ativo = true;

        Resgates = new List<Resgate>();
    }

    /// <summary>
    /// Atualiza os dados da recompensa
    /// </summary>
    public void Atualizar(
        string nome,
        string descricao,
        int pontosNecessarios,
        int? quantidadeDisponivel)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentNullException(nameof(nome));

        if (pontosNecessarios <= 0)
            throw new ArgumentException("Pontos necessários deve ser maior que zero", nameof(pontosNecessarios));

        Nome = nome;
        Descricao = descricao;
        PontosNecessarios = pontosNecessarios;
        QuantidadeDisponivel = quantidadeDisponivel;
    }

    /// <summary>
    /// Ativa a recompensa
    /// </summary>
    public void Ativar() => Ativo = true;

    /// <summary>
    /// Desativa a recompensa
    /// </summary>
    public void Desativar() => Ativo = false;

    /// <summary>
    /// Verifica se a recompensa está disponível para resgate
    /// </summary>
    public bool EstaDisponivel()
    {
        return Ativo && (!QuantidadeDisponivel.HasValue || QuantidadeDisponivel.Value > 0);
    }

    /// <summary>
    /// Reduz a quantidade disponível após um resgate
    /// </summary>
    public void ReduzirQuantidade()
    {
        if (!QuantidadeDisponivel.HasValue)
            return;

        if (QuantidadeDisponivel.Value <= 0)
            throw new InvalidOperationException("Recompensa sem quantidade disponível");

        QuantidadeDisponivel--;
    }

    /// <summary>
    /// Aumenta a quantidade disponível (devolução/estorno)
    /// </summary>
    public void AumentarQuantidade()
    {
        if (!QuantidadeDisponivel.HasValue)
            return;

        QuantidadeDisponivel++;
    }

    public override bool EhValido()
    {
        return !string.IsNullOrWhiteSpace(Nome)
            && PontosNecessarios > 0
            && (!QuantidadeDisponivel.HasValue || QuantidadeDisponivel.Value >= 0);
    }
}
