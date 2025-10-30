namespace SistemaGestaoMembros.Application.Common;

/// <summary>
/// Representa o resultado de uma operação
/// </summary>
public class Result
{
    /// <summary>
    /// Indica se a operação foi bem-sucedida
    /// </summary>
    public bool Sucesso { get; protected set; }

    /// <summary>
    /// Mensagem de erro (se houver)
    /// </summary>
    public string? Erro { get; protected set; }

    /// <summary>
    /// Lista de erros de validação
    /// </summary>
    public List<string> Erros { get; protected set; }

    protected Result(bool sucesso, string? erro = null)
    {
        Sucesso = sucesso;
        Erro = erro;
        Erros = new List<string>();
    }

    protected Result(bool sucesso, List<string> erros)
    {
        Sucesso = sucesso;
        Erros = erros ?? new List<string>();
        Erro = erros?.Any() == true ? string.Join("; ", erros) : null;
    }

    /// <summary>
    /// Cria um resultado de sucesso
    /// </summary>
    public static Result Ok() => new Result(true);

    /// <summary>
    /// Cria um resultado de falha com uma mensagem de erro
    /// </summary>
    public static Result Falha(string erro) => new Result(false, erro);

    /// <summary>
    /// Cria um resultado de falha com múltiplos erros
    /// </summary>
    public static Result Falha(List<string> erros) => new Result(false, erros);
}

/// <summary>
/// Representa o resultado de uma operação com retorno de dados
/// </summary>
public class Result<T> : Result
{
    /// <summary>
    /// Dados retornados pela operação
    /// </summary>
    public T? Dados { get; private set; }

    private Result(bool sucesso, T? dados, string? erro = null) : base(sucesso, erro)
    {
        Dados = dados;
    }

    private Result(bool sucesso, List<string> erros) : base(sucesso, erros)
    {
        Dados = default;
    }

    /// <summary>
    /// Cria um resultado de sucesso com dados
    /// </summary>
    public static Result<T> Ok(T dados) => new Result<T>(true, dados);

    /// <summary>
    /// Cria um resultado de falha com uma mensagem de erro
    /// </summary>
    public new static Result<T> Falha(string erro) => new Result<T>(false, default, erro);

    /// <summary>
    /// Cria um resultado de falha com múltiplos erros
    /// </summary>
    public new static Result<T> Falha(List<string> erros) => new Result<T>(false, erros);
}
