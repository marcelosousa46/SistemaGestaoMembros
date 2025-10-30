# Guia de Uso - Postman Collection

## 📦 Arquivos Disponíveis

- **`SistemaGestaoMembros_v2.postman_collection.json`** - Collection atualizada com autenticação avançada e auditoria
- **`SistemaGestaoMembros.postman_collection.json`** - Collection original (backup)

## 🚀 Importando no Postman

1. Abra o Postman
2. Clique em **Import**
3. Selecione o arquivo `SistemaGestaoMembros_v2.postman_collection.json`
4. A collection será importada com todas as requisições organizadas

## 🔐 Configuração de Autenticação

### Variáveis Automáticas

A collection possui variáveis que são atualizadas automaticamente:

- `{{base_url}}` - http://localhost:5047
- `{{access_token}}` - Token JWT (atualizado após login/registro/refresh)
- `{{refresh_token}}` - Refresh Token (atualizado após login/registro/refresh)

### Fluxo de Autenticação

1. **Registrar Usuário** ou **Login**
   - Os tokens são salvos automaticamente nas variáveis
   - Todas as requisições subsequentes usarão automaticamente o `{{access_token}}`

2. **Quando o token expirar** (8 horas por padrão):
   - Use **Renovar Token (Refresh)**
   - Novos tokens são gerados e salvos automaticamente
   - O refresh token antigo é revogado

## 📋 Estrutura da Collection

### 1. Autenticação
| Endpoint | Método | Auth | Descrição |
|----------|--------|------|-----------|
| Registrar Usuário | POST | Não | Cria novo usuário (role: User) |
| Login | POST | Não | Autentica usuário |
| Renovar Token | POST | Não | Gera novos tokens usando refresh token |
| Revogar Token | POST | ✅ | Revoga refresh token específico |
| Esqueci Senha | POST | Não | Gera token de reset (1h) |
| Redefinir Senha | POST | Não | Redefine senha com token |
| Alterar Senha | PUT | ✅ | Altera senha (requer senha atual) |
| Obter Usuário Autenticado | GET | ✅ | Retorna dados do usuário logado |
| Validar Token | GET | ✅ | Verifica validade do token |

### 2. Auditoria
| Endpoint | Método | Roles | Descrição |
|----------|--------|-------|-----------|
| Meus Logs | GET | Todos | Logs do usuário autenticado |
| Logs por Usuário | GET | Admin | Logs de usuário específico |
| Logs por Ação | GET | Admin | Filtra por ação (Login, Registrar, etc) |
| Logs por Período | GET | Admin | Filtra por data início/fim |
| Todos os Logs | GET | Admin | Lista todos com paginação |

### 3. Membros
| Endpoint | Método | Roles | Descrição |
|----------|--------|-------|-----------|
| Listar Todos | GET | Todos | Lista todos os membros |
| Obter por ID | GET | Todos | Busca membro por ID |
| Buscar por Nome | GET | Todos | Busca por nome |
| Obter por Status | GET | Todos | Filtra por status |
| Criar Membro | POST | Manager, Admin | Cria novo membro |
| Atualizar Membro | PUT | Manager, Admin | Atualiza membro |
| Alterar Status | PATCH | Todos | Altera status do membro |
| Remover Membro | DELETE | Admin | Remove membro |

## 🎯 Hierarquia de Roles

1. **User** (Padrão ao registrar)
   - Visualizar membros
   - Ver próprios logs de auditoria

2. **Manager**
   - Tudo de User +
   - Criar membros
   - Atualizar membros

3. **Admin**
   - Tudo de Manager +
   - Deletar membros
   - Ver todos os logs de auditoria
   - Filtrar logs por usuário, ação, período

## 🔧 Testando Diferentes Roles

### Para testar como Admin:

1. Registre um usuário normalmente
2. No banco de dados, atualize o campo `Roles` para `Admin`
3. Faça login novamente

```sql
-- No SQL Server LocalDB
UPDATE Usuarios SET Roles = 'Admin' WHERE Email = 'seu@email.com'
```

### Para testar como Manager:

```sql
UPDATE Usuarios SET Roles = 'Manager' WHERE Email = 'seu@email.com'
```

## 📝 Exemplos de Uso

### Exemplo 1: Primeiro Acesso

```
1. Registrar Usuário
   → Tokens salvos automaticamente

2. Criar Membro (se for Manager/Admin)
   → Usa o token automaticamente

3. Meus Logs
   → Vê ações realizadas (Registrar, Login, etc)
```

### Exemplo 2: Renovação de Token

```
1. Login
   → access_token e refresh_token salvos

2. (Aguardar expiração ou usar imediatamente)

3. Renovar Token
   → Envia refresh_token
   → Recebe novos tokens
   → Tokens antigos revogados

4. Continuar usando endpoints
   → Usa novo access_token automaticamente
```

### Exemplo 3: Recuperação de Senha

```
1. Esqueci Senha
   → Envia email
   → Token gerado no banco (verificar tabela Usuarios)

2. Redefinir Senha
   → Usa token do banco
   → Define nova senha
   → Todos refresh tokens são revogados

3. Login com nova senha
   → Recebe novos tokens
```

## 🔍 Consultando Logs de Auditoria

### Como usuário comum:
```
GET /api/Audit/meus-logs?quantidade=50
```
Retorna seus próprios logs de auditoria.

### Como Admin:
```
GET /api/Audit/acao/Login?quantidade=100
```
Retorna todos os logins do sistema.

```
GET /api/Audit/usuario/2?quantidade=50
```
Retorna logs do usuário com ID 2.

```
GET /api/Audit/periodo?dataInicio=2025-10-01&dataFim=2025-10-31
```
Retorna logs de outubro de 2025.

## 💡 Dicas

1. **Scripts Automáticos**: Os endpoints de login/registro/refresh atualizam as variáveis automaticamente. Não é necessário copiar/colar tokens.

2. **Autorização Automática**: Todas as requisições que requerem autenticação usam automaticamente o `{{access_token}}` do header `Authorization: Bearer`.

3. **Testando Roles**: Para testar diferentes permissões, você precisa atualizar o campo `Roles` diretamente no banco de dados e fazer login novamente.

4. **Tokens Expirados**: Se receber erro 401, use a requisição "Renovar Token" para obter novos tokens.

5. **Auditoria**: Todas as ações de autenticação são registradas automaticamente na tabela AuditLogs com IP e User-Agent.

## 🐛 Troubleshooting

### Erro 401 Unauthorized
- Token expirado: use "Renovar Token"
- Token inválido: faça login novamente
- Verificar se o token está nas variáveis: `{{access_token}}`

### Erro 403 Forbidden
- Seu usuário não tem permissão (role insuficiente)
- Verifique sua role: `GET /api/Auth/me`
- Atualize a role no banco se necessário

### Erro 400 Bad Request
- Verifique o JSON do body
- Verifique campos obrigatórios
- Leia a mensagem de erro retornada

## 📊 Monitoramento

### Background Service - Token Cleanup
O sistema possui um serviço que roda automaticamente a cada 24 horas:
- Remove tokens expirados há mais de 30 dias
- Remove tokens revogados há mais de 30 dias
- Logs disponíveis no console da API

### Verificar logs no console:
```
info: TokenCleanupService[0]
      Token Cleanup Service iniciado
info: TokenCleanupService[0]
      Limpeza concluída: 5 tokens removidos
```

## 🎓 Casos de Uso Comuns

### Caso 1: Sistema de Atendimento
1. Atendente (User) consulta membros
2. Gerente (Manager) cria/atualiza membros
3. Admin visualiza logs de todas as ações

### Caso 2: Auditoria de Segurança
1. Admin consulta logs de Login
2. Identifica tentativas suspeitas por IP
3. Revoga tokens específicos se necessário

### Caso 3: Gestão de Sessões
1. Usuário faz login em múltiplos dispositivos
2. Cada login gera um refresh token único
3. Usuário pode revogar sessões específicas
4. Redefinir senha revoga todas as sessões

---

**Última Atualização**: 29/10/2025
**Versão da API**: 1.0
**Documentação Completa**: Veja `AUTENTICACAO_AVANCADA.md`
