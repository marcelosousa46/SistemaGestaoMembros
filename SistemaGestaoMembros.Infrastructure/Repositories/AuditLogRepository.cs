using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Infrastructure.Data;

namespace SistemaGestaoMembros.Infrastructure.Repositories;

public class AuditLogRepository : Repository<AuditLog>, IAuditLogRepository
{
    public AuditLogRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<AuditLog>> ObterPorUsuarioAsync(int usuarioId, int quantidade = 100)
    {
        return await _dbSet
            .Where(log => log.UsuarioId == usuarioId)
            .OrderByDescending(log => log.DataHora)
            .Take(quantidade)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditLog>> ObterPorAcaoAsync(string acao, int quantidade = 100)
    {
        return await _dbSet
            .Where(log => log.Acao == acao)
            .OrderByDescending(log => log.DataHora)
            .Take(quantidade)
            .ToListAsync();
    }

    public async Task<IEnumerable<AuditLog>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim)
    {
        return await _dbSet
            .Where(log => log.DataHora >= dataInicio && log.DataHora <= dataFim)
            .OrderByDescending(log => log.DataHora)
            .ToListAsync();
    }
}
