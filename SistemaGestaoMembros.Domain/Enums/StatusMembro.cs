namespace SistemaGestaoMembros.Domain.Enums;

/// <summary>
/// Define os possíveis status de um membro no sistema
/// </summary>
public enum StatusMembro
{
    /// <summary>
    /// Membro ativo no sistema
    /// </summary>
    Ativo = 1,

    /// <summary>
    /// Membro inativo temporariamente
    /// </summary>
    Inativo = 2,

    /// <summary>
    /// Membro suspenso por inadimplência ou outras razões
    /// </summary>
    Suspenso = 3,

    /// <summary>
    /// Membro bloqueado permanentemente
    /// </summary>
    Bloqueado = 4
}
