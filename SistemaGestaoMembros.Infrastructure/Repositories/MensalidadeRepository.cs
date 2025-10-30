using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Enums;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Infrastructure.Data;

namespace SistemaGestaoMembros.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Mensalidades
/// </summary>
public class MensalidadeRepository : Repository<Mensalidade>, IMensalidadeRepository
{
    public MensalidadeRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Obtém uma mensalidade por ID com suas navegações
    /// </summary>
    public override async Task<Mensalidade?> ObterPorIdAsync(int id)
    {
        return await _dbSet
            .Include(m => m.Membro)
            .Include(m => m.Plano)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    /// <summary>
    /// Obtém todas as mensalidades com suas navegações
    /// </summary>
    public override async Task<IEnumerable<Mensalidade>> ObterTodosAsync()
    {
        return await _dbSet
            .Include(m => m.Membro)
            .Include(m => m.Plano)
            .OrderByDescending(m => m.DataVencimento)
            .ToListAsync();
    }

    /// <summary>
    /// Obtém mensalidades por membro
    /// </summary>
    public async Task<IEnumerable<Mensalidade>> ObterPorMembroAsync(int membroId)
    {
        return await _dbSet
            .Include(m => m.Membro)
            .Include(m => m.Plano)
            .Where(m => m.MembroId == membroId)
            .OrderByDescending(m => m.DataVencimento)
            .ToListAsync();
    }

    /// <summary>
    /// Obtém mensalidades por status
    /// </summary>
    public async Task<IEnumerable<Mensalidade>> ObterPorStatusAsync(StatusMensalidade status)
    {
        return await _dbSet
            .Include(m => m.Membro)
            .Include(m => m.Plano)
            .Where(m => m.Status == status)
            .OrderBy(m => m.DataVencimento)
            .ToListAsync();
    }

    /// <summary>
    /// Obtém mensalidades vencidas
    /// </summary>
    public async Task<IEnumerable<Mensalidade>> ObterVencidasAsync()
    {
        var hoje = DateTime.Today;
        return await _dbSet
            .Include(m => m.Membro)
            .Include(m => m.Plano)
            .Where(m => m.Status == StatusMensalidade.Pendente && m.DataVencimento < hoje)
            .OrderBy(m => m.DataVencimento)
            .ToListAsync();
    }

    /// <summary>
    /// Obtém mensalidade por competência e membro
    /// </summary>
    public async Task<Mensalidade?> ObterPorCompetenciaEMembroAsync(int membroId, string competencia)
    {
        return await _dbSet
            .Include(m => m.Membro)
            .Include(m => m.Plano)
            .FirstOrDefaultAsync(m => m.MembroId == membroId && m.Competencia == competencia);
    }

    /// <summary>
    /// Obtém mensalidades por período
    /// </summary>
    public async Task<IEnumerable<Mensalidade>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim)
    {
        return await _dbSet
            .Include(m => m.Membro)
            .Include(m => m.Plano)
            .Where(m => m.DataVencimento >= dataInicio && m.DataVencimento <= dataFim)
            .OrderBy(m => m.DataVencimento)
            .ToListAsync();
    }
}
