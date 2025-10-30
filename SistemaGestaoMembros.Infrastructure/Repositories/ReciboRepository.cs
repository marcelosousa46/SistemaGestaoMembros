using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Enums;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Infrastructure.Data;

namespace SistemaGestaoMembros.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Recibos
/// </summary>
public class ReciboRepository : Repository<Recibo>, IReciboRepository
{
    public ReciboRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Obtém recibo por número
    /// </summary>
    public async Task<Recibo?> ObterPorNumeroAsync(string numero)
    {
        return await _dbSet
            .Include(r => r.Membro)
            .Include(r => r.Itens)
            .FirstOrDefaultAsync(r => r.Numero == numero);
    }

    /// <summary>
    /// Obtém recibos por membro
    /// </summary>
    public async Task<IEnumerable<Recibo>> ObterPorMembroAsync(int membroId)
    {
        return await _dbSet
            .Include(r => r.Membro)
            .Include(r => r.Itens)
            .Where(r => r.MembroId == membroId)
            .OrderByDescending(r => r.DataEmissao)
            .ToListAsync();
    }

    /// <summary>
    /// Obtém recibos por status
    /// </summary>
    public async Task<IEnumerable<Recibo>> ObterPorStatusAsync(StatusRecibo status)
    {
        return await _dbSet
            .Include(r => r.Membro)
            .Include(r => r.Itens)
            .Where(r => r.Status == status)
            .OrderByDescending(r => r.DataEmissao)
            .ToListAsync();
    }

    /// <summary>
    /// Obtém recibos por período
    /// </summary>
    public async Task<IEnumerable<Recibo>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim)
    {
        return await _dbSet
            .Include(r => r.Membro)
            .Include(r => r.Itens)
            .Where(r => r.DataEmissao >= dataInicio && r.DataEmissao <= dataFim)
            .OrderBy(r => r.DataEmissao)
            .ToListAsync();
    }

    /// <summary>
    /// Obtém o próximo número de recibo disponível
    /// </summary>
    public async Task<string> ObterProximoNumeroReciboAsync()
    {
        var ultimoRecibo = await _dbSet
            .OrderByDescending(r => r.Id)
            .FirstOrDefaultAsync();

        if (ultimoRecibo == null)
            return "REC-00001";

        // Extrai o número do último recibo e incrementa
        var numeroAtual = int.Parse(ultimoRecibo.Numero.Split('-')[1]);
        var proximoNumero = numeroAtual + 1;

        return $"REC-{proximoNumero:D5}";
    }
}
