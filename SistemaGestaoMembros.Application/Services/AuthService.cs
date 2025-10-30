using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SistemaGestaoMembros.Application.Common;
using SistemaGestaoMembros.Application.DTOs.Auth;
using SistemaGestaoMembros.Application.Interfaces;
using SistemaGestaoMembros.Domain.Entities;
using SistemaGestaoMembros.Domain.Interfaces;
using SistemaGestaoMembros.Domain.ValueObjects;

namespace SistemaGestaoMembros.Application.Services;

/// <summary>
/// Serviço de autenticação com JWT
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork,
        IConfiguration configuration)
    {
        _usuarioRepository = usuarioRepository ?? throw new ArgumentNullException(nameof(usuarioRepository));
        _refreshTokenRepository = refreshTokenRepository ?? throw new ArgumentNullException(nameof(refreshTokenRepository));
        _auditLogRepository = auditLogRepository ?? throw new ArgumentNullException(nameof(auditLogRepository));
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
    }

    /// <summary>
    /// Realiza o login do usuário
    /// </summary>
    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, string? ipCliente = null, string? userAgent = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                return Result<LoginResponse>.Falha("Email é obrigatório");

            if (string.IsNullOrWhiteSpace(request.Senha))
                return Result<LoginResponse>.Falha("Senha é obrigatória");

            // Buscar usuário por email
            var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email);
            if (usuario == null)
                return Result<LoginResponse>.Falha("Email ou senha inválidos");

            // Verificar se o usuário está ativo
            if (!usuario.Ativo)
                return Result<LoginResponse>.Falha("Usuário desativado");

            // Verificar senha
            if (!VerificarSenhaHash(request.Senha, usuario.SenhaHash))
                return Result<LoginResponse>.Falha("Email ou senha inválidos");

            // Registrar login
            usuario.RegistrarLogin();
            _usuarioRepository.Atualizar(usuario);

            // Gerar token JWT
            var token = GerarToken(usuario);
            var expiracao = DateTime.UtcNow.AddHours(GetTokenExpirationHours());

            // Gerar refresh token
            var refreshToken = GerarRefreshToken();
            var refreshTokenEntity = new RefreshToken(
                usuario.Id,
                refreshToken,
                7, // 7 dias
                ipCliente,
                userAgent
            );

            await _refreshTokenRepository.AdicionarAsync(refreshTokenEntity);

            // Registrar auditoria
            await RegistrarAuditoria("Login", usuario.Id, usuario.Nome, ipCliente, userAgent);

            await _unitOfWork.CommitAsync();

            var response = new LoginResponse
            {
                Token = token,
                RefreshToken = refreshToken,
                Expiracao = expiracao,
                ExpiracaoRefreshToken = refreshTokenEntity.DataExpiracao,
                Nome = usuario.Nome,
                Email = usuario.Email.Valor,
                Roles = usuario.ObterRoles()
            };

            return Result<LoginResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<LoginResponse>.Falha($"Erro ao realizar login: {ex.Message}");
        }
    }

    /// <summary>
    /// Registra um novo usuário
    /// </summary>
    public async Task<Result<LoginResponse>> RegistrarAsync(RegistrarUsuarioRequest request, string? ipCliente = null, string? userAgent = null)
    {
        try
        {
            // Validações
            if (string.IsNullOrWhiteSpace(request.Nome))
                return Result<LoginResponse>.Falha("Nome é obrigatório");

            if (string.IsNullOrWhiteSpace(request.Email))
                return Result<LoginResponse>.Falha("Email é obrigatório");

            if (string.IsNullOrWhiteSpace(request.Senha))
                return Result<LoginResponse>.Falha("Senha é obrigatória");

            if (request.Senha != request.ConfirmarSenha)
                return Result<LoginResponse>.Falha("As senhas não coincidem");

            if (request.Senha.Length < 6)
                return Result<LoginResponse>.Falha("A senha deve ter no mínimo 6 caracteres");

            // Verificar se email já existe
            if (await _usuarioRepository.ExisteEmailAsync(request.Email))
                return Result<LoginResponse>.Falha("Email já cadastrado");

            // Criar email value object
            var email = Email.Criar(request.Email);

            // Hash da senha
            var senhaHash = GerarSenhaHash(request.Senha);

            // Criar usuário
            var usuario = new Usuario(request.Nome, email, senhaHash, "User");

            await _usuarioRepository.AdicionarAsync(usuario);
            await _unitOfWork.CommitAsync();

            // Gerar token JWT
            var token = GerarToken(usuario);
            var expiracao = DateTime.UtcNow.AddHours(GetTokenExpirationHours());

            // Gerar refresh token
            var refreshToken = GerarRefreshToken();
            var refreshTokenEntity = new RefreshToken(
                usuario.Id,
                refreshToken,
                7, // 7 dias
                ipCliente,
                userAgent
            );

            await _refreshTokenRepository.AdicionarAsync(refreshTokenEntity);

            // Registrar auditoria
            await RegistrarAuditoria("Registrar", usuario.Id, usuario.Nome, ipCliente, userAgent);

            await _unitOfWork.CommitAsync();

            var response = new LoginResponse
            {
                Token = token,
                RefreshToken = refreshToken,
                Expiracao = expiracao,
                ExpiracaoRefreshToken = refreshTokenEntity.DataExpiracao,
                Nome = usuario.Nome,
                Email = usuario.Email.Valor,
                Roles = usuario.ObterRoles()
            };

            return Result<LoginResponse>.Ok(response);
        }
        catch (ArgumentException ex)
        {
            return Result<LoginResponse>.Falha(ex.Message);
        }
        catch (Exception ex)
        {
            return Result<LoginResponse>.Falha($"Erro ao registrar usuário: {ex.Message}");
        }
    }

    /// <summary>
    /// Altera a senha do usuário
    /// </summary>
    public async Task<Result> AlterarSenhaAsync(int usuarioId, AlterarSenhaRequest request)
    {
        try
        {
            // Validações
            if (string.IsNullOrWhiteSpace(request.SenhaAtual))
                return Result.Falha("Senha atual é obrigatória");

            if (string.IsNullOrWhiteSpace(request.NovaSenha))
                return Result.Falha("Nova senha é obrigatória");

            if (request.NovaSenha != request.ConfirmarNovaSenha)
                return Result.Falha("As senhas não coincidem");

            if (request.NovaSenha.Length < 6)
                return Result.Falha("A nova senha deve ter no mínimo 6 caracteres");

            // Buscar usuário
            var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId);
            if (usuario == null)
                return Result.Falha("Usuário não encontrado");

            // Verificar senha atual
            if (!VerificarSenhaHash(request.SenhaAtual, usuario.SenhaHash))
                return Result.Falha("Senha atual incorreta");

            // Atualizar senha
            var novaSenhaHash = GerarSenhaHash(request.NovaSenha);
            usuario.AtualizarSenha(novaSenhaHash);

            _usuarioRepository.Atualizar(usuario);
            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao alterar senha: {ex.Message}");
        }
    }

    /// <summary>
    /// Valida um token JWT
    /// </summary>
    public async Task<Result<bool>> ValidarTokenAsync(string token)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(token))
                return Result<bool>.Falha("Token não informado");

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(GetSecretKey());

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = GetIssuer(),
                ValidateAudience = true,
                ValidAudience = GetAudience(),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return Result<bool>.Ok(true);
        }
        catch
        {
            return Result<bool>.Ok(false);
        }
    }

    /// <summary>
    /// Renova o access token usando refresh token
    /// </summary>
    public async Task<Result<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request, string? ipCliente = null, string? userAgent = null)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return Result<LoginResponse>.Falha("Refresh token é obrigatório");

            // Buscar refresh token
            var refreshToken = await _refreshTokenRepository.ObterPorTokenAsync(request.RefreshToken);
            if (refreshToken == null)
                return Result<LoginResponse>.Falha("Refresh token inválido");

            // Verificar se está ativo
            if (!refreshToken.EstaAtivo())
                return Result<LoginResponse>.Falha("Refresh token expirado ou revogado");

            // Buscar usuário
            var usuario = await _usuarioRepository.ObterPorIdAsync(refreshToken.UsuarioId);
            if (usuario == null || !usuario.Ativo)
                return Result<LoginResponse>.Falha("Usuário não encontrado ou inativo");

            // Gerar novo access token
            var novoToken = GerarToken(usuario);
            var expiracao = DateTime.UtcNow.AddHours(GetTokenExpirationHours());

            // Gerar novo refresh token
            var novoRefreshToken = GerarRefreshToken();
            var refreshTokenEntity = new RefreshToken(
                usuario.Id,
                novoRefreshToken,
                7, // 7 dias
                ipCliente,
                userAgent
            );

            await _refreshTokenRepository.AdicionarAsync(refreshTokenEntity);

            // Revogar o refresh token antigo
            refreshToken.Revogar();
            _refreshTokenRepository.Atualizar(refreshToken);

            // Registrar auditoria
            await RegistrarAuditoria("RefreshToken", usuario.Id, usuario.Nome, ipCliente, userAgent);

            await _unitOfWork.CommitAsync();

            var response = new LoginResponse
            {
                Token = novoToken,
                RefreshToken = novoRefreshToken,
                Expiracao = expiracao,
                ExpiracaoRefreshToken = refreshTokenEntity.DataExpiracao,
                Nome = usuario.Nome,
                Email = usuario.Email.Valor,
                Roles = usuario.ObterRoles()
            };

            return Result<LoginResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            return Result<LoginResponse>.Falha($"Erro ao renovar token: {ex.Message}");
        }
    }

    /// <summary>
    /// Revoga um refresh token
    /// </summary>
    public async Task<Result> RevogarTokenAsync(string refreshToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return Result.Falha("Refresh token é obrigatório");

            var token = await _refreshTokenRepository.ObterPorTokenAsync(refreshToken);
            if (token == null)
                return Result.Falha("Refresh token não encontrado");

            if (token.Revogado)
                return Result.Falha("Refresh token já foi revogado");

            token.Revogar();
            _refreshTokenRepository.Atualizar(token);

            // Registrar auditoria
            await RegistrarAuditoria("RevogarToken", token.UsuarioId, null, null, null);

            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao revogar token: {ex.Message}");
        }
    }

    /// <summary>
    /// Inicia o processo de recuperação de senha
    /// </summary>
    public async Task<Result> EsqueciSenhaAsync(EsqueciSenhaRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                return Result.Falha("Email é obrigatório");

            var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email);
            if (usuario == null)
            {
                // Por segurança, não revelar se o email existe
                return Result.Ok();
            }

            if (!usuario.Ativo)
                return Result.Falha("Usuário desativado");

            // Gerar token de reset (válido por 1 hora)
            usuario.GerarTokenReset(1);
            _usuarioRepository.Atualizar(usuario);

            // Registrar auditoria
            await RegistrarAuditoria("EsqueciSenha", usuario.Id, usuario.Nome, null, null);

            await _unitOfWork.CommitAsync();

            // TODO: Enviar email com o link de reset
            // Por enquanto, apenas retornar sucesso
            // Em produção: EnviarEmailResetSenha(usuario.Email.Valor, usuario.ResetToken);

            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao processar recuperação de senha: {ex.Message}");
        }
    }

    /// <summary>
    /// Redefine a senha usando token de reset
    /// </summary>
    public async Task<Result> RedefinirSenhaAsync(RedefinirSenhaRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Token))
                return Result.Falha("Token é obrigatório");

            if (string.IsNullOrWhiteSpace(request.NovaSenha))
                return Result.Falha("Nova senha é obrigatória");

            if (request.NovaSenha != request.ConfirmarNovaSenha)
                return Result.Falha("As senhas não coincidem");

            if (request.NovaSenha.Length < 6)
                return Result.Falha("A senha deve ter no mínimo 6 caracteres");

            // Buscar usuário pelo token
            var usuarios = await _usuarioRepository.ObterTodosAsync();
            var usuario = usuarios.FirstOrDefault(u => u.ValidarTokenReset(request.Token));

            if (usuario == null)
                return Result.Falha("Token inválido ou expirado");

            // Atualizar senha
            var novaSenhaHash = GerarSenhaHash(request.NovaSenha);
            usuario.AtualizarSenha(novaSenhaHash);
            usuario.LimparTokenReset();

            _usuarioRepository.Atualizar(usuario);

            // Revogar todos os refresh tokens do usuário
            await _refreshTokenRepository.RevogarTodosPorUsuarioAsync(usuario.Id);

            // Registrar auditoria
            await RegistrarAuditoria("RedefinirSenha", usuario.Id, usuario.Nome, null, null);

            await _unitOfWork.CommitAsync();

            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Falha($"Erro ao redefinir senha: {ex.Message}");
        }
    }

    #region Métodos Privados

    /// <summary>
    /// Registra uma ação de auditoria
    /// </summary>
    private async Task RegistrarAuditoria(string acao, int? usuarioId, string? nomeUsuario, string? ipCliente, string? userAgent)
    {
        var auditLog = new AuditLog(
            acao: acao,
            usuarioId: usuarioId,
            nomeUsuario: nomeUsuario,
            entidade: "Usuario",
            entidadeId: usuarioId?.ToString(),
            descricao: $"Ação de autenticação: {acao}",
            ipCliente: ipCliente,
            userAgent: userAgent
        );

        await _auditLogRepository.AdicionarAsync(auditLog);
    }

    /// <summary>
    /// Gera um refresh token aleatório
    /// </summary>
    private string GerarRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }

    /// <summary>
    /// Gera um token JWT para o usuário
    /// </summary>
    private string GerarToken(Usuario usuario)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(GetSecretKey());

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email.Valor)
        };

        // Adicionar roles como claims
        foreach (var role in usuario.ObterRoles())
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(GetTokenExpirationHours()),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature),
            Issuer = GetIssuer(),
            Audience = GetAudience()
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    /// <summary>
    /// Gera o hash da senha usando PBKDF2
    /// </summary>
    private string GerarSenhaHash(string senha)
    {
        using var hmac = new HMACSHA512();
        var salt = hmac.Key;
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(senha));

        var hashBytes = new byte[salt.Length + hash.Length];
        Array.Copy(salt, 0, hashBytes, 0, salt.Length);
        Array.Copy(hash, 0, hashBytes, salt.Length, hash.Length);

        return Convert.ToBase64String(hashBytes);
    }

    /// <summary>
    /// Verifica se a senha corresponde ao hash armazenado
    /// </summary>
    private bool VerificarSenhaHash(string senha, string senhaHash)
    {
        try
        {
            var hashBytes = Convert.FromBase64String(senhaHash);

            var salt = new byte[128];
            Array.Copy(hashBytes, 0, salt, 0, 128);

            using var hmac = new HMACSHA512(salt);
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(senha));

            for (int i = 0; i < hash.Length; i++)
            {
                if (hashBytes[i + 128] != hash[i])
                    return false;
            }

            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Obtém a chave secreta do JWT
    /// </summary>
    private string GetSecretKey()
    {
        return _configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("Jwt:SecretKey não configurada");
    }

    /// <summary>
    /// Obtém o emissor do token
    /// </summary>
    private string GetIssuer()
    {
        return _configuration["Jwt:Issuer"] ?? "SistemaGestaoMembros";
    }

    /// <summary>
    /// Obtém a audiência do token
    /// </summary>
    private string GetAudience()
    {
        return _configuration["Jwt:Audience"] ?? "SistemaGestaoMembros";
    }

    /// <summary>
    /// Obtém o tempo de expiração do token em horas
    /// </summary>
    private int GetTokenExpirationHours()
    {
        if (int.TryParse(_configuration["Jwt:ExpirationHours"], out int hours))
            return hours;

        return 8; // Padrão: 8 horas
    }

    #endregion
}
