using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface base para repositórios genéricos
/// </summary>
/// <typeparam name="T">Tipo da entidade</typeparam>
public interface IRepository<T> where T : EntityBase
{
    /// <summary>
    /// Obtém uma entidade por seu identificador
    /// </summary>
    Task<T?> ObterPorIdAsync(int id);

    /// <summary>
    /// Obtém todas as entidades
    /// </summary>
    Task<IEnumerable<T>> ObterTodosAsync();

    /// <summary>
    /// Adiciona uma nova entidade
    /// </summary>
    Task AdicionarAsync(T entidade);

    /// <summary>
    /// Atualiza uma entidade existente
    /// </summary>
    void Atualizar(T entidade);

    /// <summary>
    /// Remove uma entidade
    /// </summary>
    void Remover(T entidade);

    /// <summary>
    /// Verifica se uma entidade existe
    /// </summary>
    Task<bool> ExisteAsync(int id);
}
