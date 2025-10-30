using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Infrastructure.Data;

namespace SistemaGestaoMembros.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Recompensas
/// </summary>
public class RecompensaRepository : Repository<Recompensa>, IRecompensaRepository
{
    public RecompensaRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Recompensa>> ObterAtivasAsync()
    {
        return await _dbSet.Where(r => r.Ativo).ToListAsync();
    }

    public async Task<IEnumerable<Recompensa>> ObterDisponiveisAsync()
    {
        return await _dbSet
            .Where(r => r.Ativo && (!r.QuantidadeDisponivel.HasValue || r.QuantidadeDisponivel > 0))
            .ToListAsync();
    }
}
