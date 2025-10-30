using AutoMapper;
using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Recibo;
using SistemaGestaoMembros.Application.Interfaces;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Interfaces;

namespace SistemaGestaoMembros.Application.Services;

/// <summary>
/// Serviço de gerenciamento de recibos
/// </summary>
public class ReciboService : IReciboService
{
    private readonly IReciboRepository _reciboRepository;
    private readonly IMembroRepository _membroRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ReciboService(
        IReciboRepository reciboRepository,
        IMembroRepository membroRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper)
    {
        _reciboRepository = reciboRepository ?? throw new ArgumentNullException(nameof(reciboRepository));
        _membroRepository = membroRepository ?? throw new ArgumentNullException(nameof(membroRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
    }

    /// <summary>
    /// Cria um novo recibo
    /// </summary>
    public async Task<Result<ReciboResponse>> CriarAsync(CriarReciboRequest request)
    {
        try
        {
            // Validar se membro existe
            if (!await _membroRepository.ExisteAsync(request.MembroId))
                return Result<ReciboResponse>.Falha("Membro não encontrado");

            // Gerar próximo número de recibo
            var numeroRecibo = await _reciboRepository.ObterProximoNumeroReciboAsync();

            // Criar recibo
            var recibo = new Recibo(
                numeroRecibo,
                request.MembroId,
                request.ValorTotal,
                request.FormaPagamento,
                request.Descricao
            );

            // Adicionar itens
            foreach (var itemRequest in request.Itens)
            {
                var item = new ReciboItem(
                    recibo.Id,
                    itemRequest.Descricao,
                    itemRequest.Valor,
                    itemRequest.MensalidadeId
                );
                recibo.AdicionarItem(item);
            }

            await _reciboRepository.AdicionarAsync(recibo);
            await _unitOfWork.CommitAsync();

            var response = _mapper.Map<ReciboResponse>(recibo);
            return Result<ReciboResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<ReciboResponse>.Falha($"Erro ao criar recibo: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém um recibo por ID
    /// </summary>
    public async Task<Result<ReciboResponse>> ObterPorIdAsync(int id)
    {
        try
        {
            var recibo = await _reciboRepository.ObterPorIdAsync(id);
            if (recibo == null)
                return Result<ReciboResponse>.Falha("Recibo não encontrado");

            var response = _mapper.Map<ReciboResponse>(recibo);
            return Result<ReciboResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<ReciboResponse>.Falha($"Erro ao buscar recibo: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém um recibo por número
    /// </summary>
    public async Task<Result<ReciboResponse>> ObterPorNumeroAsync(string numero)
    {
        try
        {
            var recibo = await _reciboRepository.ObterPorNumeroAsync(numero);
            if (recibo == null)
                return Result<ReciboResponse>.Falha("Recibo não encontrado");

            var response = _mapper.Map<ReciboResponse>(recibo);
            return Result<ReciboResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<ReciboResponse>.Falha($"Erro ao buscar recibo: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém recibos de um membro
    /// </summary>
    public async Task<Result<IEnumerable<ReciboResponse>>> ObterPorMembroAsync(int membroId)
    {
        try
        {
            var recibos = await _reciboRepository.ObterPorMembroAsync(membroId);
            var response = _mapper.Map<IEnumerable<ReciboResponse>>(recibos);
            return Result<IEnumerable<ReciboResponse>>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<ReciboResponse>>.Falha($"Erro ao buscar recibos: {ex.Message}");
        }
    }

    /// <summary>
    /// Cancela um recibo
    /// </summary>
    public async Task<Result> CancelarAsync(int id)
    {
        try
        {
            var recibo = await _reciboRepository.ObterPorIdAsync(id);
            if (recibo == null)
                return Result.Falha("Recibo não encontrado");

            recibo.Cancelar();
            _reciboRepository.Atualizar(recibo);
            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Falha(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao cancelar recibo: {ex.Message}");
        }
    }

    /// <summary>
    /// Estorna um recibo
    /// </summary>
    public async Task<Result> EstornarAsync(int id)
    {
        try
        {
            var recibo = await _reciboRepository.ObterPorIdAsync(id);
            if (recibo == null)
                return Result.Falha("Recibo não encontrado");

            recibo.Estornar();
            _reciboRepository.Atualizar(recibo);
            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (InvalidOperationException ex)
        {
            return Result.Falha(ex.Message);
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao estornar recibo: {ex.Message}");
        }
    }
}
