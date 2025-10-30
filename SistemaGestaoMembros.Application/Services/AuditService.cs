using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Audit;
using SistemaGestaoMembros.Application.Interfaces;
using SistemaGestaoMembros.Domain.Interfaces;

namespace SistemaGestaoMembros.Application.Services;

/// <summary>
/// Serviço de auditoria
/// </summary>
public class AuditService : IAuditService
{
    private readonly IAuditLogRepository _auditLogRepository;

    public AuditService(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
    }

    /// <summary>
    /// Obtém logs de auditoria por usuário
    /// </summary>
    public async Task<Result<IEnumerable<AuditLogDto>>> ObterPorUsuarioAsync(int usuarioId, int quantidade = 100)
    {
        try
        {
            var logs = await _auditLogRepository.ObterPorUsuarioAsync(usuarioId, quantidade);

            var dtos = logs.Select(log => new AuditLogDto
            {
                Id = log.Id,
                UsuarioId = log.UsuarioId,
                NomeUsuario = log.NomeUsuario,
                Acao = log.Acao,
                Entidade = log.Entidade,
                EntidadeId = log.EntidadeId,
                Descricao = log.Descricao,
                DataHora = log.DataHora,
                IpCliente = log.IpCliente,
                UserAgent = log.UserAgent,
                DadosAdicionais = log.DadosAdicionais
            });

            return Result<IEnumerable<AuditLogDto>>.Ok(dtos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<AuditLogDto>>.Falha($"Erro ao obter logs de auditoria: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém logs de auditoria por ação
    /// </summary>
    public async Task<Result<IEnumerable<AuditLogDto>>> ObterPorAcaoAsync(string acao, int quantidade = 100)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(acao))
                return Result<IEnumerable<AuditLogDto>>.Falha("Ação é obrigatória");

            var logs = await _auditLogRepository.ObterPorAcaoAsync(acao, quantidade);

            var dtos = logs.Select(log => new AuditLogDto
            {
                Id = log.Id,
                UsuarioId = log.UsuarioId,
                NomeUsuario = log.NomeUsuario,
                Acao = log.Acao,
                Entidade = log.Entidade,
                EntidadeId = log.EntidadeId,
                Descricao = log.Descricao,
                DataHora = log.DataHora,
                IpCliente = log.IpCliente,
                UserAgent = log.UserAgent,
                DadosAdicionais = log.DadosAdicionais
            });

            return Result<IEnumerable<AuditLogDto>>.Ok(dtos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<AuditLogDto>>.Falha($"Erro ao obter logs de auditoria: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém logs de auditoria por período
    /// </summary>
    public async Task<Result<IEnumerable<AuditLogDto>>> ObterPorPeriodoAsync(DateTime dataInicio, DateTime dataFim)
    {
        try
        {
            if (dataInicio > dataFim)
                return Result<IEnumerable<AuditLogDto>>.Falha("Data de início não pode ser maior que data de fim");

            var logs = await _auditLogRepository.ObterPorPeriodoAsync(dataInicio, dataFim);

            var dtos = logs.Select(log => new AuditLogDto
            {
                Id = log.Id,
                UsuarioId = log.UsuarioId,
                NomeUsuario = log.NomeUsuario,
                Acao = log.Acao,
                Entidade = log.Entidade,
                EntidadeId = log.EntidadeId,
                Descricao = log.Descricao,
                DataHora = log.DataHora,
                IpCliente = log.IpCliente,
                UserAgent = log.UserAgent,
                DadosAdicionais = log.DadosAdicionais
            });

            return Result<IEnumerable<AuditLogDto>>.Ok(dtos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<AuditLogDto>>.Falha($"Erro ao obter logs de auditoria: {ex.Message}");
        }
    }

    /// <summary>
    /// Obtém todos os logs de auditoria com paginação
    /// </summary>
    public async Task<Result<IEnumerable<AuditLogDto>>> ObterTodosAsync(int pagina = 1, int tamanhoPagina = 50)
    {
        try
        {
            if (pagina < 1)
                return Result<IEnumerable<AuditLogDto>>.Falha("Página deve ser maior que zero");

            if (tamanhoPagina < 1 || tamanhoPagina > 100)
                return Result<IEnumerable<AuditLogDto>>.Falha("Tamanho da página deve estar entre 1 e 100");

            var logs = await _auditLogRepository.ObterTodosAsync();

            var paginados = logs
                .OrderByDescending(log => log.DataHora)
                .Skip((pagina - 1) * tamanhoPagina)
                .Take(tamanhoPagina);

            var dtos = paginados.Select(log => new AuditLogDto
            {
                Id = log.Id,
                UsuarioId = log.UsuarioId,
                NomeUsuario = log.NomeUsuario,
                Acao = log.Acao,
                Entidade = log.Entidade,
                EntidadeId = log.EntidadeId,
                Descricao = log.Descricao,
                DataHora = log.DataHora,
                IpCliente = log.IpCliente,
                UserAgent = log.UserAgent,
                DadosAdicionais = log.DadosAdicionais
            });

            return Result<IEnumerable<AuditLogDto>>.Ok(dtos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<AuditLogDto>>.Falha($"Erro ao obter logs de auditoria: {ex.Message}");
        }
    }
}
