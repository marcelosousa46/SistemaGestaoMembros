namespace SistemaGestaoMembros.Domain.Entities;

/// <summary>
/// Classe base para todas as entidades do domínio
/// </summary>
public abstract class EntityBase
{
    /// <summary>
    /// Identificador único da entidade
    /// </summary>
    public int Id { get; protected set; }

    /// <summary>
    /// Valida se a entidade é válida
    /// </summary>
    public abstract bool EhValido();

    public override bool Equals(object? obj)
    {
        if (obj is not EntityBase other)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        if (GetType() != other.GetType())
            return false;

        if (Id == 0 || other.Id == 0)
            return false;

        return Id == other.Id;
    }

    public override int GetHashCode()
    {
        return (GetType().ToString() + Id).GetHashCode();
    }

    public static bool operator ==(EntityBase? a, EntityBase? b)
    {
        if (a is null && b is null)
            return true;

        if (a is null || b is null)
            return false;

        return a.Equals(b);
    }

    public static bool operator !=(EntityBase? a, EntityBase? b)
    {
        return !(a == b);
    }
}
