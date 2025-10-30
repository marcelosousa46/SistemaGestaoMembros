using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Enums;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Domain.ValueObjects;
using SistemaGestaoMembros.Infrastructure.Data;

namespace SistemaGestaoMembros.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Membros
/// </summary>
public class MembroRepository : Repository<Membro>, IMembroRepository
{
    public MembroRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Obtém um membro por CPF
    /// </summary>
    public async Task<Membro?> ObterPorCpfAsync(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            throw new ArgumentNullException(nameof(cpf));

        var cpfLimpo = new string(cpf.Where(char.IsDigit).ToArray());
        var cpfObj = Cpf.Criar(cpfLimpo);
        var membros = await _dbSet.ToListAsync();
        return membros.FirstOrDefault(m => m.CPF.Valor == cpfLimpo);
    }

    /// <summary>
    /// Obtém um membro por código
    /// </summary>
    public async Task<Membro?> ObterPorCodigoAsync(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentNullException(nameof(codigo));

        return await _dbSet.FirstOrDefaultAsync(m => m.Codigo == codigo);
    }

    /// <summary>
    /// Obtém membros por status
    /// </summary>
    public async Task<IEnumerable<Membro>> ObterPorStatusAsync(StatusMembro status)
    {
        return await _dbSet.Where(m => m.Status == status).ToListAsync();
    }

    /// <summary>
    /// Busca membros por nome
    /// </summary>
    public async Task<IEnumerable<Membro>> BuscarPorNomeAsync(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentNullException(nameof(nome));

        return await _dbSet
            .Where(m => m.Nome.Contains(nome))
            .ToListAsync();
    }

    /// <summary>
    /// Verifica se já existe um membro com o CPF informado
    /// </summary>
    public async Task<bool> ExisteCpfAsync(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return false;

        var cpfLimpo = new string(cpf.Where(char.IsDigit).ToArray());
        var membros = await _dbSet.ToListAsync();
        return membros.Any(m => m.CPF.Valor == cpfLimpo);
    }

    /// <summary>
    /// Verifica se já existe um membro com o código informado
    /// </summary>
    public async Task<bool> ExisteCodigoAsync(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            return false;

        return await _dbSet.AnyAsync(m => m.Codigo == codigo);
    }
}
