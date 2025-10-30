using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Domain.Interfaces;

/// <summary>
/// Interface específica para o repositório de Programa de Fidelidade
/// </summary>
public interface IProgramaFidelidadeRepository : IRepository<ProgramaFidelidade>
{
    /// <summary>
    /// Obtém o programa de fidelidade de um membro
    /// </summary>
    Task<ProgramaFidelidade?> ObterPorMembroAsync(int membroId);
}
