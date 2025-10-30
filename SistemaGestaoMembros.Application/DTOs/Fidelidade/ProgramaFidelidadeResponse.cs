namespace SistemaGestaoMembros.Application.DTOs.Fidelidade;

/// <summary>
/// DTO de resposta com os dados do programa de fidelidade
/// </summary>
public class ProgramaFidelidadeResponse
{
    public int Id { get; set; }
    public int MembroId { get; set; }
    public string NomeMembro { get; set; } = string.Empty;
    public int PontosAtuais { get; set; }
    public int PontosTotaisAcumulados { get; set; }
}
