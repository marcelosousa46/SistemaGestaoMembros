namespace SistemaGestaoMembros.Domain.Enums;

/// <summary>
/// Roles/Perfis de usuário do sistema
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Usuário comum - acesso básico
    /// </summary>
    User = 1,

    /// <summary>
    /// Gerente - acesso intermediário
    /// </summary>
    Manager = 2,

    /// <summary>
    /// Administrador - acesso total
    /// </summary>
    Admin = 3
}
