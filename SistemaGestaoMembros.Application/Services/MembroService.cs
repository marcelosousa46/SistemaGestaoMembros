using AutoMapper;
using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Membro;
using SistemaGestaoMembros.Application.Interfaces;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Enums;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Domain.ValueObjects;

namespace SistemaGestaoMembros.Application.Services;

/// <summary>
/// Serviço de gerenciamento de membros
/// </summary>
public class MembroService : IMembroService
{
    private readonly IMembroRepository _membroRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public MembroService(
        IMembroRepository membroRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _membroRepository = membroRepository ?? throw new ArgumentNullException(nameof(membroRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <summary>
    /// Cria um novo membro
    /// </summary>
    public async Task<Result<MembroResponse>> CriarAsync(CriarMembroRequest request)
    {
        try
        {
            // Validar se CPF já existe
            if (await _membroRepository.ExisteCpfAsync(request.CPF))
                return Result<MembroResponse>.Falha("CPF já cadastrado no sistema");

            // Validar se código já existe
            if (await _membroRepository.ExisteCodigoAsync(request.Codigo))
                return Result<MembroResponse>.Falha("Código já cadastrado no sistema");

            // Criar ValueObjects
            var cpf = Cpf.Criar(request.CPF);
            var email = Email.Criar(request.Email);

            // Criar entidade
            var membro = new Membro(
                request.Codigo,
                request.Nome,
                cpf,
                request.RG,
                request.DataNascimento,
                email,
                request.Celular,
                request.Logradouro,
                request.Numero,
                request.Bairro,
                request.Cidade,
                request.Estado,
                request.CEP,
                request.Telefone,
                request.Complemento,
                request.Observacoes
            );

            await _membroRepository.AdicionarAsync(membro);
            await _unitOfWork.CommitAsync();

            var response = _mapper.Map<MembroResponse>(membro);
            return Result<MembroResponse>.Ok(response);
        }
        catch (ArgumentException ex)
        {
            return Result<MembroResponse>.Falha(ex.Message);
        }
        catch (Exception ex)
        {
            return Result<MembroResponse>.Falha($"Erro ao criar membro: {ex.Message}");
        }
    }

    /// <summary>
    /// Atualiza um membro existente
    /// </summary>
    public async Task<Result<MembroResponse>> AtualizarAsync(AtualizarMembroRequest request)
    {
        try
        {
            var membro = await _membroRepository.ObterPorIdAsync(request.Id);
            if (membro == null)
                return Result<MembroResponse>.Falha("Membro não encontrado");

            var email = Email.Criar(request.Email);

            membro.Atualizar(
                request.Nome,
                request.RG,
                request.DataNascimento,
                email,
                request.Celular,
                request.Logradouro,
                request.Numero,
                request.Bairro,
                request.Cidade,
                request.Estado,
                request.CEP,
                request.Telefone,
                request.Complemento,
                request.Observacoes
            );

            _membroRepository.Atualizar(membro);
            await _unitOfWork.CommitAsync();

            var response = _mapper.Map<MembroResponse>(membro);
            return Result<MembroResponse>.Ok(response);
        }
        catch (ArgumentException ex)
        {
            return Result<MembroResponse>.Falha(ex.Message);
        }
        catch (Exception ex)
        {
            return Result<MembroResponse>.Falha($"Erro ao atualizar membro: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém um membro por ID
    /// </summary>
    public async Task<Result<MembroResponse>> ObterPorIdAsync(int id)
    {
        try
        {
            var membro = await _membroRepository.ObterPorIdAsync(id);
            if (membro == null)
                return Result<MembroResponse>.Falha("Membro não encontrado");

            var response = _mapper.Map<MembroResponse>(membro);
            return Result<MembroResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<MembroResponse>.Falha($"Erro ao buscar membro: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém todos os membros
    /// </summary>
    public async Task<Result<IEnumerable<MembroResponse>>> ObterTodosAsync()
    {
        try
        {
            var membros = await _membroRepository.ObterTodosAsync();
            var response = _mapper.Map<IEnumerable<MembroResponse>>(membros);
            return Result<IEnumerable<MembroResponse>>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<MembroResponse>>.Falha($"Erro ao listar membros: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém membros por status
    /// </summary>
    public async Task<Result<IEnumerable<MembroResponse>>> ObterPorStatusAsync(StatusMembro status)
    {
        try
        {
            var membros = await _membroRepository.ObterPorStatusAsync(status);
            var response = _mapper.Map<IEnumerable<MembroResponse>>(membros);
            return Result<IEnumerable<MembroResponse>>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<MembroResponse>>.Falha($"Erro ao buscar membros por status: {ex.Message}");
        }
    }

    /// <summary>
    /// Busca membros por nome
    /// </summary>
    public async Task<Result<IEnumerable<MembroResponse>>> BuscarPorNomeAsync(string nome)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(nome))
                return Result<IEnumerable<MembroResponse>>.Falha("Nome não pode ser vazio");

            var membros = await _membroRepository.BuscarPorNomeAsync(nome);
            var response = _mapper.Map<IEnumerable<MembroResponse>>(membros);
            return Result<IEnumerable<MembroResponse>>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<MembroResponse>>.Falha($"Erro ao buscar membros: {ex.Message}");
        }
    }

    /// <summary>
    /// Altera o status de um membro
    /// </summary>
    public async Task<Result> AlterarStatusAsync(int id, StatusMembro novoStatus)
    {
        try
        {
            var membro = await _membroRepository.ObterPorIdAsync(id);
            if (membro == null)
                return Result.Falha("Membro não encontrado");

            membro.AlterarStatus(novoStatus);
            _membroRepository.Atualizar(membro);
            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao alterar status: {ex.Message}");
        }
    }

    /// <summary>
    /// Remove um membro
    /// </summary>
    public async Task<Result> RemoverAsync(int id)
    {
        try
        {
            var membro = await _membroRepository.ObterPorIdAsync(id);
            if (membro == null)
                return Result.Falha("Membro não encontrado");

            _membroRepository.Remover(membro);
            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao remover membro: {ex.Message}");
        }
    }
}
