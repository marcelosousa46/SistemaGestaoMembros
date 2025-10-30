using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Infrastructure.Data;

namespace SistemaGestaoMembros.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Planos
/// </summary>
public class PlanoRepository : Repository<Plano>, IPlanoRepository
{
    public PlanoRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Plano>> ObterAtivoAsync()
    {
        return await _dbSet.Where(p => p.Ativo).ToListAsync();
    }

    public async Task<Plano?> ObterPorNomeAsync(string nome)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Nome == nome);
    }
}
