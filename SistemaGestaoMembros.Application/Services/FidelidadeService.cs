using AutoMapper;
using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Fidelidade;
using SistemaGestaoMembros.Application.Interfaces;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Enums;
using SistemaGestaoMembros.Domain.Interfaces;

namespace SistemaGestaoMembros.Application.Services;

/// <summary>
/// Serviço de gerenciamento do programa de fidelidade
/// </summary>
public class FidelidadeService : IFidelidadeService
{
    private readonly IProgramaFidelidadeRepository _programaFidelidadeRepository;
    private readonly IRecompensaRepository _recompensaRepository;
    private readonly IResgateRepository _resgateRepository;
    private readonly IMembroRepository _membroRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public FidelidadeService(
        IProgramaFidelidadeRepository programaFidelidadeRepository,
        IRecompensaRepository recompensaRepository,
        IResgateRepository resgateRepository,
        IMembroRepository membroRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _programaFidelidadeRepository = programaFidelidadeRepository ?? throw new ArgumentNullException(nameof(programaFidelidadeRepository));
        _recompensaRepository = recompensaRepository ?? throw new ArgumentNullException(nameof(recompensaRepository));
        _resgateRepository = resgateRepository ?? throw new ArgumentNullException(nameof(resgateRepository));
        _membroRepository = membroRepository ?? throw new ArgumentNullException(nameof(membroRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <summary>
    /// Obtém o programa de fidelidade de um membro
    /// </summary>
    public async Task<Result<ProgramaFidelidadeResponse>> ObterPorMembroAsync(int membroId)
    {
        try
        {
            // Verificar se membro existe
            if (!await _membroRepository.ExisteAsync(membroId))
                return Result<ProgramaFidelidadeResponse>.Falha("Membro não encontrado");

            // Buscar programa de fidelidade
            var programa = await _programaFidelidadeRepository.ObterPorMembroAsync(membroId);

            // Se não existir, criar um novo
            if (programa == null)
            {
                programa = new ProgramaFidelidade(membroId);
                await _programaFidelidadeRepository.AdicionarAsync(programa);
                await _unitOfWork.CommitAsync();
            }

            var response = _mapper.Map<ProgramaFidelidadeResponse>(programa);
            return Result<ProgramaFidelidadeResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<ProgramaFidelidadeResponse>.Falha($"Erro ao buscar programa de fidelidade: {ex.Message}");
        }
    }

    /// <summary>
    /// Adiciona pontos ao programa de fidelidade de um membro
    /// </summary>
    public async Task<Result> AdicionarPontosAsync(int membroId, int pontos, string descricao, int? mensalidadeId = null)
    {
        try
        {
            var programa = await _programaFidelidadeRepository.ObterPorMembroAsync(membroId);
            if (programa == null)
            {
                programa = new ProgramaFidelidade(membroId);
                await _programaFidelidadeRepository.AdicionarAsync(programa);
            }

            programa.AdicionarPontos(pontos);
            _programaFidelidadeRepository.Atualizar(programa);

            // Criar histórico
            var historico = new HistoricoPontos(
                membroId,
                TipoMovimentoPonto.Credito,
                pontos,
                descricao,
                mensalidadeId
            );

            await _unitOfWork.CommitAsync();
            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao adicionar pontos: {ex.Message}");
        }
    }

    /// <summary>
    /// Resgata uma recompensa
    /// </summary>
    public async Task<Result> ResgatarRecompensaAsync(ResgatarRecompensaRequest request)
    {
        try
        {
            // Validar membro
            if (!await _membroRepository.ExisteAsync(request.MembroId))
                return Result.Falha("Membro não encontrado");

            // Validar recompensa
            var recompensa = await _recompensaRepository.ObterPorIdAsync(request.RecompensaId);
            if (recompensa == null)
                return Result.Falha("Recompensa não encontrada");

            if (!recompensa.EstaDisponivel())
                return Result.Falha("Recompensa não disponível");

            // Validar programa de fidelidade
            var programa = await _programaFidelidadeRepository.ObterPorMembroAsync(request.MembroId);
            if (programa == null)
                return Result.Falha("Programa de fidelidade não encontrado");

            // Validar pontos suficientes
            if (!programa.TemPontosSuficientes(recompensa.PontosNecessarios))
                return Result.Falha("Pontos insuficientes para o resgate");

            // Remover pontos do programa
            programa.RemoverPontos(recompensa.PontosNecessarios);

            // Reduzir quantidade disponível da recompensa
            recompensa.ReduzirQuantidade();

            // Criar resgate
            var resgate = new Resgate(
                request.MembroId,
                request.RecompensaId,
                recompensa.PontosNecessarios
            );

            // Criar histórico
            var historico = new HistoricoPontos(
                request.MembroId,
                TipoMovimentoPonto.Resgate,
                recompensa.PontosNecessarios,
                $"Resgate de recompensa: {recompensa.Nome}"
            );

            _programaFidelidadeRepository.Atualizar(programa);
            _recompensaRepository.Atualizar(recompensa);
            await _resgateRepository.AdicionarAsync(resgate);

            await _unitOfWork.CommitAsync();
            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao resgatar recompensa: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém todas as recompensas disponíveis
    /// </summary>
    public async Task<Result<IEnumerable<RecompensaResponse>>> ObterRecompensasDisponiveisAsync()
    {
        try
        {
            var recompensas = await _recompensaRepository.ObterDisponiveisAsync();
            var response = _mapper.Map<IEnumerable<RecompensaResponse>>(recompensas);
            return Result<IEnumerable<RecompensaResponse>>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<RecompensaResponse>>.Falha($"Erro ao buscar recompensas: {ex.Message}");
        }
    }

    /// <summary>
    /// Aprova um resgate
    /// </summary>
    public async Task<Result> AprovarResgateAsync(int resgateId)
    {
        try
        {
            var resgate = await _resgateRepository.ObterPorIdAsync(resgateId);
            if (resgate == null)
                return Result.Falha("Resgate não encontrado");

            resgate.Aprovar();
            _resgateRepository.Atualizar(resgate);
            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Falha(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao aprovar resgate: {ex.Message}");
        }
    }

    /// <summary>
    /// Cancela um resgate
    /// </summary>
    public async Task<Result> CancelarResgateAsync(int resgateId)
    {
        try
        {
            var resgate = await _resgateRepository.ObterPorIdAsync(resgateId);
            if (resgate == null)
                return Result.Falha("Resgate não encontrado");

            // Devolver pontos ao programa de fidelidade
            var programa = await _programaFidelidadeRepository.ObterPorMembroAsync(resgate.MembroId);
            if (programa != null)
            {
                programa.AdicionarPontos(resgate.PontosUtilizados);

                // Criar histórico de estorno
                var historico = new HistoricoPontos(
                    resgate.MembroId,
                    TipoMovimentoPonto.Estorno,
                    resgate.PontosUtilizados,
                    $"Estorno de resgate cancelado"
                );

                _programaFidelidadeRepository.Atualizar(programa);
            }

            // Devolver quantidade à recompensa
            var recompensa = await _recompensaRepository.ObterPorIdAsync(resgate.RecompensaId);
            if (recompensa != null)
            {
                recompensa.AumentarQuantidade();
                _recompensaRepository.Atualizar(recompensa);
            }

            resgate.Cancelar();
            _resgateRepository.Atualizar(resgate);
            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Falha(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao cancelar resgate: {ex.Message}");
        }
    }
}
