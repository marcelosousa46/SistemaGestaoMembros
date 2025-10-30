using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Infrastructure.Data;

namespace SistemaGestaoMembros.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Programa de Fidelidade
/// </summary>
public class ProgramaFidelidadeRepository : Repository<ProgramaFidelidade>, IProgramaFidelidadeRepository
{
    public ProgramaFidelidadeRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<ProgramaFidelidade?> ObterPorMembroAsync(int membroId)
    {
        return await _dbSet
            .Include(p => p.Membro)
            .FirstOrDefaultAsync(p => p.MembroId == membroId);
    }
}
