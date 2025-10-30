using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Infrastructure.Data;

namespace SistemaGestaoMembros.Infrastructure.Repositories;

/// <summary>
/// Implementação base do repositório genérico
/// </summary>
/// <typeparam name="T">Tipo da entidade</typeparam>
public class Repository<T> : IRepository<T> where T : EntityBase
{
    protected readonly ApplicationDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = context.Set<T>();
    }

    /// <summary>
    /// Obtém uma entidade por seu identificador
    /// </summary>
    public virtual async Task<T?> ObterPorIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    /// <summary>
    /// Obtém todas as entidades
    /// </summary>
    public virtual async Task<IEnumerable<T>> ObterTodosAsync()
    {
        return await _dbSet.ToListAsync();
    }

    /// <summary>
    /// Adiciona uma nova entidade
    /// </summary>
    public virtual async Task AdicionarAsync(T entidade)
    {
        if (entidade == null)
            throw new ArgumentNullException(nameof(entidade));

        await _dbSet.AddAsync(entidade);
    }

    /// <summary>
    /// Atualiza uma entidade existente
    /// </summary>
    public virtual void Atualizar(T entidade)
    {
        if (entidade == null)
            throw new ArgumentNullException(nameof(entidade));

        _dbSet.Update(entidade);
    }

    /// <summary>
    /// Remove uma entidade
    /// </summary>
    public virtual void Remover(T entidade)
    {
        if (entidade == null)
            throw new ArgumentNullException(nameof(entidade));

        _dbSet.Remove(entidade);
    }

    /// <summary>
    /// Verifica se uma entidade existe
    /// </summary>
    public virtual async Task<bool> ExisteAsync(int id)
    {
        return await _dbSet.AnyAsync(e => e.Id == id);
    }
}
