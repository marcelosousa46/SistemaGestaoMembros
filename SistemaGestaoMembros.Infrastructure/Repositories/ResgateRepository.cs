using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Enums;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Infrastructure.Data;

namespace SistemaGestaoMembros.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Resgates
/// </summary>
public class ResgateRepository : Repository<Resgate>, IResgateRepository
{
    public ResgateRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Resgate>> ObterPorMembroAsync(int membroId)
    {
        return await _dbSet
            .Include(r => r.Membro)
            .Include(r => r.Recompensa)
            .Where(r => r.MembroId == membroId)
            .OrderByDescending(r => r.DataResgate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Resgate>> ObterPorStatusAsync(StatusResgate status)
    {
        return await _dbSet
            .Include(r => r.Membro)
            .Include(r => r.Recompensa)
            .Where(r => r.Status == status)
            .OrderBy(r => r.DataResgate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Resgate>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim)
    {
        return await _dbSet
            .Include(r => r.Membro)
            .Include(r => r.Recompensa)
            .Where(r => r.DataResgate >= dataInicio && r.DataResgate <= dataFim)
            .OrderBy(r => r.DataResgate)
            .ToListAsync();
    }
}
