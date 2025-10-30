using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Infrastructure.Data;

namespace SistemaGestaoMembros.Infrastructure.Repositories;

public class RefreshTokenRepository : Repository<RefreshToken>, IRefreshTokenRepository
{
    public RefreshTokenRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<RefreshToken?> ObterPorTokenAsync(string token)
    {
        return await _dbSet
            .Include(rt => rt.Usuario)
            .FirstOrDefaultAsync(rt => rt.Token == token);
    }

    public async Task<IEnumerable<RefreshToken>> ObterAtivosPorUsuarioAsync(int usuarioId)
    {
        return await _dbSet
            .Where(rt => rt.UsuarioId == usuarioId && !rt.Revogado && rt.DataExpiracao > DateTime.UtcNow)
            .ToListAsync();
    }

    public async Task RevogarTodosPorUsuarioAsync(int usuarioId)
    {
        var tokens = await _dbSet
            .Where(rt => rt.UsuarioId == usuarioId && !rt.Revogado)
            .ToListAsync();

        foreach (var token in tokens)
        {
            token.Revogar();
        }
    }
}
