namespace SistemaGestaoMembros.Application.DTOs.Membro;

/// <summary>
/// DTO para atualização de um membro existente
/// </summary>
public class AtualizarMembroRequest
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string RG { get; set; } = string.Empty;
    public DateTime DataNascimento { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string Celular { get; set; } = string.Empty;
    public string Logradouro { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string? Complemento { get; set; }
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string CEP { get; set; } = string.Empty;
    public string? Observacoes { get; set; }
}
