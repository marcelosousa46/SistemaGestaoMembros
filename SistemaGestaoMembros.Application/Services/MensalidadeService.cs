using AutoMapper;
using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Mensalidade;
using SistemaGestaoMembros.Application.Interfaces;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Interfaces;

namespace SistemaGestaoMembros.Application.Services;

/// <summary>
/// Serviço de gerenciamento de mensalidades
/// </summary>
public class MensalidadeService : IMensalidadeService
{
    private readonly IMensalidadeRepository _mensalidadeRepository;
    private readonly IMembroRepository _membroRepository;
    private readonly IPlanoRepository _planoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public MensalidadeService(
        IMensalidadeRepository mensalidadeRepository,
        IMembroRepository membroRepository,
        IPlanoRepository planoRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _mensalidadeRepository = mensalidadeRepository ?? throw new ArgumentNullException(nameof(mensalidadeRepository));
        _membroRepository = membroRepository ?? throw new ArgumentNullException(nameof(membroRepository));
        _planoRepository = planoRepository ?? throw new ArgumentNullException(nameof(planoRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <summary>
    /// Cria uma nova mensalidade
    /// </summary>
    public async Task<Result<MensalidadeResponse>> CriarAsync(CriarMensalidadeRequest request)
    {
        try
        {
            // Validar se membro existe
            if (!await _membroRepository.ExisteAsync(request.MembroId))
                return Result<MensalidadeResponse>.Falha("Membro não encontrado");

            // Validar se plano existe
            if (!await _planoRepository.ExisteAsync(request.PlanoId))
                return Result<MensalidadeResponse>.Falha("Plano não encontrado");

            // Verificar se já existe mensalidade para o membro nessa competência
            var mensalidadeExistente = await _mensalidadeRepository
                .ObterPorCompetenciaEMembroAsync(request.MembroId, request.Competencia);

            if (mensalidadeExistente != null)
                return Result<MensalidadeResponse>.Falha("Já existe mensalidade para este membro nesta competência");

            var mensalidade = new Mensalidade(
                request.MembroId,
                request.PlanoId,
                request.Competencia,
                request.DataVencimento,
                request.ValorOriginal
            );

            await _mensalidadeRepository.AdicionarAsync(mensalidade);
            await _unitOfWork.CommitAsync();

            var response = _mapper.Map<MensalidadeResponse>(mensalidade);
            return Result<MensalidadeResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<MensalidadeResponse>.Falha($"Erro ao criar mensalidade: {ex.Message}");
        }
    }

    /// <summary>
    /// Registra o pagamento de uma mensalidade
    /// </summary>
    public async Task<Result<MensalidadeResponse>> PagarAsync(PagarMensalidadeRequest request)
    {
        try
        {
            var mensalidade = await _mensalidadeRepository.ObterPorIdAsync(request.MensalidadeId);
            if (mensalidade == null)
                return Result<MensalidadeResponse>.Falha("Mensalidade não encontrada");

            // Aplicar desconto se houver
            if (request.ValorDesconto > 0)
                mensalidade.AplicarDesconto(request.ValorDesconto);

            // Aplicar multa e juros se houver
            if (request.ValorMulta > 0 || request.ValorJuros > 0)
                mensalidade.AplicarMultaEJuros(request.ValorMulta, request.ValorJuros);

            // Registrar pagamento
            mensalidade.RegistrarPagamento(
                request.ValorPago,
                request.FormaPagamento,
                request.DataPagamento
            );

            _mensalidadeRepository.Atualizar(mensalidade);
            await _unitOfWork.CommitAsync();

            var response = _mapper.Map<MensalidadeResponse>(mensalidade);
            return Result<MensalidadeResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<MensalidadeResponse>.Falha($"Erro ao registrar pagamento: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém uma mensalidade por ID
    /// </summary>
    public async Task<Result<MensalidadeResponse>> ObterPorIdAsync(int id)
    {
        try
        {
            var mensalidade = await _mensalidadeRepository.ObterPorIdAsync(id);
            if (mensalidade == null)
                return Result<MensalidadeResponse>.Falha("Mensalidade não encontrada");

            var response = _mapper.Map<MensalidadeResponse>(mensalidade);
            return Result<MensalidadeResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<MensalidadeResponse>.Falha($"Erro ao buscar mensalidade: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém mensalidades de um membro
    /// </summary>
    public async Task<Result<IEnumerable<MensalidadeResponse>>> ObterPorMembroAsync(int membroId)
    {
        try
        {
            var mensalidades = await _mensalidadeRepository.ObterPorMembroAsync(membroId);
            var response = _mapper.Map<IEnumerable<MensalidadeResponse>>(mensalidades);
            return Result<IEnumerable<MensalidadeResponse>>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<MensalidadeResponse>>.Falha($"Erro ao buscar mensalidades: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém todas as mensalidades
    /// </summary>
    public async Task<Result<IEnumerable<MensalidadeResponse>>> ObterTodasAsync()
    {
        try
        {
            var mensalidades = await _mensalidadeRepository.ObterTodosAsync();
            var response = _mapper.Map<IEnumerable<MensalidadeResponse>>(mensalidades);
            return Result<IEnumerable<MensalidadeResponse>>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<MensalidadeResponse>>.Falha($"Erro ao buscar mensalidades: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém mensalidades vencidas
    /// </summary>
    public async Task<Result<IEnumerable<MensalidadeResponse>>> ObterVencidasAsync()
    {
        try
        {
            var mensalidades = await _mensalidadeRepository.ObterVencidasAsync();
            var response = _mapper.Map<IEnumerable<MensalidadeResponse>>(mensalidades);
            return Result<IEnumerable<MensalidadeResponse>>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<MensalidadeResponse>>.Falha($"Erro ao buscar mensalidades vencidas: {ex.Message}");
        }
    }

    /// <summary>
    /// Cancela uma mensalidade
    /// </summary>
    public async Task<Result> CancelarAsync(int id)
    {
        try
        {
            var mensalidade = await _mensalidadeRepository.ObterPorIdAsync(id);
            if (mensalidade == null)
                return Result.Falha("Mensalidade não encontrada");

            mensalidade.Cancelar();
            _mensalidadeRepository.Atualizar(mensalidade);
            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao cancelar mensalidade: {ex.Message}");
        }
    }
}
