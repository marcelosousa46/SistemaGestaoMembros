# 🔐 Autenticação Avançada - Guia de Implementação

## ✅ O que já foi Implementado

### 1. Domain Layer
- ✅ `UserRole.cs` - Enum com roles (User, Manager, Admin)
- ✅ `RefreshToken.cs` - Entidade para refresh tokens
- ✅ `AuditLog.cs` - Entidade para logs de auditoria
- ✅ `IRefreshTokenRepository.cs` - Interface de repositório
- ✅ `IAuditLogRepository.cs` - Interface de repositório
- ✅ **Usuario.cs** atualizado com:
  - Campos `ResetToken` e `ResetTokenExpiracao`
  - Coleção `RefreshTokens`
  - Métodos `GerarTokenReset()`, `ValidarTokenReset()`, `LimparTokenReset()`

### 2. Application Layer - DTOs
- ✅ `RefreshTokenRequest.cs`
- ✅ `EsqueciSenhaRequest.cs`
- ✅ `RedefinirSenhaRequest.cs`
- ✅ `LoginResponse.cs` - Atualizado com RefreshToken e ExpiracaoRefreshToken

### 3. Infrastructure Layer
- ✅ `RefreshTokenRepository.cs`
- ✅ `AuditLogRepository.cs`

## 📋 Próximos Passos para Completar

### Passo 1: Configurações EF Core

Criar em `Infrastructure/Data/Configurations/`:

**RefreshTokenConfiguration.cs**:
```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Infrastructure.Data.Configurations;

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");
        builder.HasKey(rt => rt.Id);

        builder.Property(rt => rt.Token)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(rt => rt.Token).IsUnique();

        builder.Property(rt => rt.IpCliente).HasMaxLength(50);
        builder.Property(rt => rt.UserAgent).HasMaxLength(500);

        builder.HasOne(rt => rt.Usuario)
            .WithMany(u => u.RefreshTokens)
            .HasForeignKey(rt => rt.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
```

**AuditLogConfiguration.cs**:
```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SistemaGestaoMembros.Domain.Entities;

namespace SistemaGestaoMembros.Infrastructure.Data.Configurations;

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("AuditLogs");
        builder.HasKey(al => al.Id);

        builder.Property(al => al.Acao).IsRequired().HasMaxLength(100);
        builder.Property(al => al.NomeUsuario).HasMaxLength(200);
        builder.Property(al => al.Entidade).HasMaxLength(100);
        builder.Property(al => al.EntidadeId).HasMaxLength(50);
        builder.Property(al => al.Descricao).HasMaxLength(1000);
        builder.Property(al => al.IpCliente).HasMaxLength(50);
        builder.Property(al => al.UserAgent).HasMaxLength(500);

        builder.HasIndex(al => al.UsuarioId);
        builder.HasIndex(al => al.Acao);
        builder.HasIndex(al => al.DataHora);
    }
}
```

**Atualizar UsuarioConfiguration.cs**:
```csharp
// Adicionar após a configuração de Roles:
builder.Property(u => u.ResetToken).HasMaxLength(500);
builder.Property(u => u.ResetTokenExpiracao);
```

### Passo 2: Atualizar ApplicationDbContext

Em `Infrastructure/Data/ApplicationDbContext.cs`:

```csharp
public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
```

### Passo 3: Atualizar DependencyInjection (Infrastructure)

```csharp
services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
services.AddScoped<IAuditLogRepository, AuditLogRepository>();
```

### Passo 4: Expandir IAuthService

Em `Application/Interfaces/IAuthService.cs`, adicionar:

```csharp
Task<Result<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request, string? ipCliente, string? userAgent);
Task<Result> RevogarTokenAsync(string refreshToken);
Task<Result> EsqueciSenhaAsync(EsqueciSenhaRequest request);
Task<Result> RedefinirSenhaAsync(RedefinirSenhaRequest request);
```

### Passo 5: Expandir AuthService

No `AuthService.cs`, adicionar métodos:

1. **GerarRefreshToken()** - Privado
```csharp
private string GerarRefreshToken()
{
    return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
}
```

2. **RefreshTokenAsync()** - Renova access token
3. **RevogarTokenAsync()** - Revoga refresh token
4. **EsqueciSenhaAsync()** - Gera token de reset e envia email
5. **RedefinirSenhaAsync()** - Redefine senha com token

6. **RegistrarAuditoria()** - Método privado helper

7. Atualizar **LoginAsync()** e **RegistrarAsync()** para:
   - Gerar refresh token
   - Registrar auditoria

### Passo 6: Criar IAuditService

```csharp
public interface IAuditService
{
    Task RegistrarAsync(string acao, int? usuarioId = null, string? nomeUsuario = null,
        string? entidade = null, string? entidadeId = null, string? descricao = null,
        string? ipCliente = null, string? userAgent = null, string? dadosAdicionais = null);

    Task<Result<IEnumerable<AuditLogResponse>>> ObterPorUsuarioAsync(int usuarioId, int quantidade = 100);
    Task<Result<IEnumerable<AuditLogResponse>>> ObterPorPeriodoAsync(DateTime inicio, DateTime fim);
}
```

### Passo 7: Expandir AuthController

Adicionar endpoints:

```csharp
[HttpPost("refresh-token")]
[AllowAnonymous]
public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)

[HttpPost("revogar-token")]
[Authorize]
public async Task<IActionResult> RevogarToken([FromBody] RefreshTokenRequest request)

[HttpPost("esqueci-senha")]
[AllowAnonymous]
public async Task<IActionResult> EsqueciSenha([FromBody] EsqueciSenhaRequest request)

[HttpPost("redefinir-senha")]
[AllowAnonymous]
public async Task<IActionResult> RedefinirSenha([FromBody] RedefinirSenhaRequest request)
```

### Passo 8: Adicionar Autorização por Role

Em controllers que precisam:

```csharp
[Authorize(Roles = "Admin")]
[HttpDelete("{id}")]
public async Task<IActionResult> Deletar(int id)

[Authorize(Roles = "Admin,Manager")]
[HttpPut("{id}")]
public async Task<IActionResult> Atualizar(int id)
```

### Passo 9: Helper para obter contexto HTTP

Criar `Application/Services/HttpContextService.cs`:

```csharp
public interface IHttpContextService
{
    string? ObterIpCliente();
    string? ObterUserAgent();
    int? ObterUsuarioIdAutenticado();
}
```

Registrar no DI:
```csharp
services.AddHttpContextAccessor();
services.AddScoped<IHttpContextService, HttpContextService>();
```

### Passo 10: Migration

```bash
dotnet ef migrations add AddAdvancedAuth --project SistemaGestaoMembros.Infrastructure --startup-project SistemaGestaoMembros.API
dotnet ef database update --project SistemaGestaoMembros.Infrastructure --startup-project SistemaGestaoMembros.API
```

## 🧪 Testes Sugeridos

1. **Refresh Token**:
   - Login → Usar refresh_token para renovar → Verificar novo access_token
   - Tentar usar refresh_token revogado → Deve falhar

2. **Esqueci Senha**:
   - Solicitar reset → Verificar token gerado
   - Redefinir com token válido → Deve funcionar
   - Tentar usar token expirado → Deve falhar

3. **Roles**:
   - Criar usuário Admin, Manager e User
   - Testar acesso a endpoints restritos por role

4. **Audit Logs**:
   - Verificar logs de login, logout, alteração de senha
   - Consultar logs por usuário e período

## 📦 Pacotes Adicionais Necessários

Nenhum! Todos os pacotes necessários já estão instalados.

## ⚠️ Considerações de Segurança

1. **Refresh Tokens**: Armazenar com segurança, revogar tokens antigos
2. **Reset Tokens**: Expiração curta (1 hora), uso único
3. **Audit Logs**: Não logar informações sensíveis (senhas, tokens completos)
4. **Rate Limiting**: Implementar limite de tentativas de login
5. **HTTPS**: Sempre usar HTTPS em produção

## 🎯 Prioridades de Implementação

1. **Alta**: Refresh Token, Audit Logging
2. **Média**: Esqueci Senha (requer configuração de email)
3. **Baixa**: Roles avançadas (podem ser implementadas conforme necessidade)
