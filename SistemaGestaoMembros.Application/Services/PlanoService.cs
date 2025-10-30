using AutoMapper;
using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Plano;
using SistemaGestaoMembros.Application.Interfaces;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Interfaces;

namespace SistemaGestaoMembros.Application.Services;

/// <summary>
/// Serviço para operações relacionadas a planos
/// </summary>
public class PlanoService : IPlanoService
{
    private readonly IPlanoRepository _planoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PlanoService(
        IPlanoRepository planoRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _planoRepository = planoRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<PlanoResponse>>> ObterTodosAsync()
    {
        try
        {
            var planos = await _planoRepository.ObterTodosAsync();
            var planosResponse = _mapper.Map<IEnumerable<PlanoResponse>>(planos);
            return Result<IEnumerable<PlanoResponse>>.Ok(planosResponse);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<PlanoResponse>>.Falha($"Erro ao obter planos: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<PlanoResponse>>> ObterAtivosAsync()
    {
        try
        {
            var planos = await _planoRepository.ObterAtivosAsync();
            var planosResponse = _mapper.Map<IEnumerable<PlanoResponse>>(planos);
            return Result<IEnumerable<PlanoResponse>>.Ok(planosResponse);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<PlanoResponse>>.Falha($"Erro ao obter planos ativos: {ex.Message}");
        }
    }

    public async Task<Result<PlanoResponse>> ObterPorIdAsync(int id)
    {
        try
        {
            var plano = await _planoRepository.ObterPorIdAsync(id);
            if (plano == null)
                return Result<PlanoResponse>.Falha("Plano não encontrado");

            var planoResponse = _mapper.Map<PlanoResponse>(plano);
            return Result<PlanoResponse>.Ok(planoResponse);
        }
        catch (Exception ex)
        {
            return Result<PlanoResponse>.Falha($"Erro ao obter plano: {ex.Message}");
        }
    }

    public async Task<Result<PlanoResponse>> CriarAsync(CriarPlanoRequest request)
    {
        try
        {
            // Validar nome único
            var planoExistente = await _planoRepository.ObterPorNomeAsync(request.Nome);
            if (planoExistente != null)
                return Result<PlanoResponse>.Falha("Já existe um plano com esse nome");

            // Criar entidade
            var plano = new Plano(
                request.Nome,
                request.Descricao,
                request.ValorMensal,
                request.DiaVencimento,
                request.PermiteDesconto,
                request.DescontoMaximo,
                request.MultiplicadorPontos
            );

            // Adicionar e salvar
            await _planoRepository.AdicionarAsync(plano);
            await _unitOfWork.CommitAsync();

            var planoResponse = _mapper.Map<PlanoResponse>(plano);
            return Result<PlanoResponse>.Ok(planoResponse);
        }
        catch (ArgumentException ex)
        {
            return Result<PlanoResponse>.Falha(ex.Message);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            return Result<PlanoResponse>.Falha($"Erro ao criar plano: {ex.Message}");
        }
    }

    public async Task<Result<PlanoResponse>> AtualizarAsync(AtualizarPlanoRequest request)
    {
        try
        {
            // Buscar plano existente
            var plano = await _planoRepository.ObterPorIdAsync(request.Id);
            if (plano == null)
                return Result<PlanoResponse>.Falha("Plano não encontrado");

            // Verificar nome único (exceto o próprio)
            var planoComMesmoNome = await _planoRepository.ObterPorNomeAsync(request.Nome);
            if (planoComMesmoNome != null && planoComMesmoNome.Id != request.Id)
                return Result<PlanoResponse>.Falha("Já existe outro plano com esse nome");

            // Atualizar
            plano.Atualizar(
                request.Nome,
                request.Descricao,
                request.ValorMensal,
                request.DiaVencimento,
                request.PermiteDesconto,
                request.DescontoMaximo,
                request.MultiplicadorPontos
            );

            _planoRepository.Atualizar(plano);
            await _unitOfWork.CommitAsync();

            var planoResponse = _mapper.Map<PlanoResponse>(plano);
            return Result<PlanoResponse>.Ok(planoResponse);
        }
        catch (ArgumentException ex)
        {
            return Result<PlanoResponse>.Falha(ex.Message);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            return Result<PlanoResponse>.Falha($"Erro ao atualizar plano: {ex.Message}");
        }
    }

    public async Task<Result> AtivarAsync(int id)
    {
        try
        {
            var plano = await _planoRepository.ObterPorIdAsync(id);
            if (plano == null)
                return Result.Falha("Plano não encontrado");

            plano.Ativar();
            _planoRepository.Atualizar(plano);
            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            return Result.Falha($"Erro ao ativar plano: {ex.Message}");
        }
    }

    public async Task<Result> DesativarAsync(int id)
    {
        try
        {
            var plano = await _planoRepository.ObterPorIdAsync(id);
            if (plano == null)
                return Result.Falha("Plano não encontrado");

            plano.Desativar();
            _planoRepository.Atualizar(plano);
            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            return Result.Falha($"Erro ao desativar plano: {ex.Message}");
        }
    }

    public async Task<Result> ExcluirAsync(int id)
    {
        try
        {
            var plano = await _planoRepository.ObterPorIdAsync(id);
            if (plano == null)
                return Result.Falha("Plano não encontrado");

            // Verificar se há dependências (membros ou mensalidades)
            var temMembros = await _planoRepository.TemMembrosVinculadosAsync(id);
            if (temMembros)
                return Result.Falha("Não é possível excluir um plano com membros vinculados. Desative-o ao invés de excluir.");

            _planoRepository.Remover(plano);
            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            return Result.Falha($"Erro ao excluir plano: {ex.Message}");
        }
    }
}
