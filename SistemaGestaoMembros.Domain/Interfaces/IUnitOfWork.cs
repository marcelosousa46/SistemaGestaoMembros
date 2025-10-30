namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface para o padrão Unit of Work
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// Confirma todas as alterações pendentes no contexto
    /// </summary>
    Task<int> CommitAsync();

    /// <summary>
    /// Descarta todas as alterações pendentes
    /// </summary>
    Task RollbackAsync();
}
