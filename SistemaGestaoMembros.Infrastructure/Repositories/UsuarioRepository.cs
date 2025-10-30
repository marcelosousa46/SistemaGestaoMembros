using Microsoft.EntityFrameworkCore;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Infrastructure.Data;

namespace SistemaGestaoMembros.Infrastructure.Repositories;

/// <summary>
/// Implementação do repositório de Usuários
/// </summary>
public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// Obtém um usuário por email
    /// </summary>
    public async Task<Usuario?> ObterPorEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentNullException(nameof(email));

        var emailLimpo = email.Trim().ToLower();
        var usuarios = await _dbSet.ToListAsync();
        return usuarios.FirstOrDefault(u => u.Email.Valor.ToLower() == emailLimpo);
    }

    /// <summary>
    /// Verifica se já existe um usuário com o email informado
    /// </summary>
    public async Task<bool> ExisteEmailAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        var emailLimpo = email.Trim().ToLower();
        var usuarios = await _dbSet.ToListAsync();
        return usuarios.Any(u => u.Email.Valor.ToLower() == emailLimpo);
    }

    /// <summary>
    /// Obtém todos os usuários ativos
    /// </summary>
    public async Task<IEnumerable<Usuario>> ObterAtivosAsync()
    {
        return await _dbSet.Where(u => u.Ativo).ToListAsync();
    }
}
