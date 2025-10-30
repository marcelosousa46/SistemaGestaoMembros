# 🏢 Sistema de Gestão de Membros

Sistema completo para gerenciamento de membros, mensalidades, recibos e programa de fidelidade, desenvolvido com **Clean Architecture** e **SOLID Principles**.

## 📋 Índice

- [Sobre o Projeto](#sobre-o-projeto)
- [Tecnologias Utilizadas](#tecnologias-utilizadas)
- [Arquitetura](#arquitetura)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Funcionalidades](#funcionalidades)
- [Configuração e Instalação](#configuração-e-instalação)
- [Uso da API](#uso-da-api)
- [Modelo de Dados](#modelo-de-dados)
- [Padrões Implementados](#padrões-implementados)

## 🎯 Sobre o Projeto

Sistema desenvolvido para gerenciar membros de uma organização, incluindo:
- Cadastro completo de membros com validação de CPF
- Gerenciamento de planos e mensalidades
- Emissão de recibos automáticos
- Programa de fidelidade com pontos e recompensas
- Controle de pagamentos, multas e juros

## 🚀 Tecnologias Utilizadas

- **.NET 8.0** - Framework principal
- **ASP.NET Core Web API** - API RESTful
- **Entity Framework Core 9.0** - ORM
- **SQL Server** - Banco de dados
- **AutoMapper** - Mapeamento de objetos
- **FluentValidation** - Validação de dados
- **Swagger/OpenAPI** - Documentação da API

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture**, dividido em 4 camadas:

```
┌─────────────────────────────────────┐
│          API Layer                  │
│    (Controllers, Middleware)        │
├─────────────────────────────────────┤
│      Application Layer              │
│  (Services, DTOs, Interfaces)       │
├─────────────────────────────────────┤
│     Infrastructure Layer            │
│ (Repositories, DbContext, EF Core)  │
├─────────────────────────────────────┤
│         Domain Layer                │
│  (Entities, ValueObjects, Enums)    │
└─────────────────────────────────────┘
```

### Camadas

#### 1. **Domain Layer** (Núcleo)
- Entidades de domínio
- Value Objects (CPF, Email)
- Enums (Status, FormaPagamento, etc.)
- Interfaces de repositório
- Regras de negócio

#### 2. **Application Layer**
- Interfaces de serviços
- DTOs (Request/Response)
- Implementação dos serviços
- AutoMapper Profiles
- Validadores (FluentValidation)
- Result Pattern

#### 3. **Infrastructure Layer**
- Implementação dos repositórios
- Entity Framework DbContext
- Configurações Fluent API
- Migrations
- Unit of Work

#### 4. **API Layer**
- Controllers RESTful
- Middleware de exceções
- Configuração de DI
- Swagger

## 📁 Estrutura do Projeto

```
SistemaGestaoMembros/
├── SistemaGestaoMembros.Domain/
│   ├── Entities/
│   │   ├── Membro.cs
│   │   ├── Plano.cs
│   │   ├── Mensalidade.cs
│   │   ├── Recibo.cs
│   │   ├── ProgramaFidelidade.cs
│   │   └── ...
│   ├── Enums/
│   │   ├── StatusMembro.cs
│   │   ├── StatusMensalidade.cs
│   │   └── ...
│   ├── ValueObjects/
│   │   ├── Cpf.cs
│   │   └── Email.cs
│   └── Interfaces/
│       ├── IRepository.cs
│       ├── IUnitOfWork.cs
│       └── ...
│
├── SistemaGestaoMembros.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   ├── Validators/
│   └── Mappings/
│
├── SistemaGestaoMembros.Infrastructure/
│   ├── Data/
│   │   ├── ApplicationDbContext.cs
│   │   └── Configurations/
│   └── Repositories/
│
└── SistemaGestaoMembros.API/
    ├── Controllers/
    ├── Middleware/
    └── Program.cs
```

## ✨ Funcionalidades

### 👥 Gestão de Membros
- ✅ Cadastro de membros com validação de CPF
- ✅ Atualização de dados cadastrais
- ✅ Consulta por ID, nome ou status
- ✅ Alteração de status (Ativo, Inativo, Suspenso, Bloqueado)
- ✅ Endereço completo

### 💰 Gestão de Planos e Mensalidades
- ✅ Cadastro de planos com valores e regras
- ✅ Geração de mensalidades
- ✅ Registro de pagamentos
- ✅ Cálculo automático de multas e juros
- ✅ Aplicação de descontos
- ✅ Controle de mensalidades vencidas

### 🧾 Gestão de Recibos
- ✅ Geração automática de números de recibo
- ✅ Emissão de recibos com múltiplos itens
- ✅ Vinculação com mensalidades
- ✅ Cancelamento e estorno de recibos
- ✅ Consulta por número ou membro

### 🎁 Programa de Fidelidade
- ✅ Acúmulo de pontos por pagamento
- ✅ Catálogo de recompensas
- ✅ Resgate de recompensas
- ✅ Histórico de movimentação de pontos
- ✅ Controle de estoque de recompensas
- ✅ Aprovação e cancelamento de resgates

## ⚙️ Configuração e Instalação

### Pré-requisitos

- .NET 8.0 SDK
- SQL Server (LocalDB ou SQL Server Express)
- Visual Studio 2022 / VS Code / Rider

### Passos de Instalação

1. **Clone o repositório**
```bash
git clone https://github.com/seu-usuario/sistema-gestao-membros.git
cd SistemaGestaoMembros
```

2. **Restaure as dependências**
```bash
dotnet restore
```

3. **Configure a Connection String**

Edite o arquivo `appsettings.json` na pasta `SistemaGestaoMembros.API`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=SistemaGestaoMembros;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

4. **Instale o EF Core Tools (se necessário)**
```bash
dotnet tool install --global dotnet-ef
```

5. **Crie o banco de dados**
```bash
dotnet ef database update --project SistemaGestaoMembros.Infrastructure --startup-project SistemaGestaoMembros.API
```

6. **Execute a aplicação**
```bash
dotnet run --project SistemaGestaoMembros.API
```

7. **Acesse o Swagger**
```
http://localhost:5047
```

## 📡 Uso da API

### Endpoints Principais

#### Membros
```http
GET    /api/Membros                    # Lista todos os membros
GET    /api/Membros/{id}               # Obtém membro por ID
GET    /api/Membros/buscar/{nome}      # Busca por nome
GET    /api/Membros/status/{status}    # Filtra por status
POST   /api/Membros                    # Cria novo membro
PUT    /api/Membros/{id}               # Atualiza membro
PATCH  /api/Membros/{id}/status        # Altera status
DELETE /api/Membros/{id}               # Remove membro
```

#### Mensalidades
```http
GET    /api/Mensalidades/{id}                 # Obtém mensalidade
GET    /api/Mensalidades/membro/{membroId}    # Mensalidades do membro
GET    /api/Mensalidades/vencidas             # Mensalidades vencidas
POST   /api/Mensalidades                      # Cria mensalidade
POST   /api/Mensalidades/pagar                # Registra pagamento
DELETE /api/Mensalidades/{id}                 # Cancela mensalidade
```

#### Recibos
```http
GET    /api/Recibos/{id}                  # Obtém recibo
GET    /api/Recibos/numero/{numero}       # Busca por número
GET    /api/Recibos/membro/{membroId}     # Recibos do membro
POST   /api/Recibos                       # Cria recibo
POST   /api/Recibos/{id}/cancelar         # Cancela recibo
POST   /api/Recibos/{id}/estornar         # Estorna recibo
```

#### Fidelidade
```http
GET    /api/Fidelidade/membro/{membroId}         # Programa do membro
GET    /api/Fidelidade/recompensas               # Recompensas disponíveis
POST   /api/Fidelidade/resgatar                  # Resgata recompensa
POST   /api/Fidelidade/resgates/{id}/aprovar     # Aprova resgate
POST   /api/Fidelidade/resgates/{id}/cancelar    # Cancela resgate
```

### Exemplo de Requisição

**Criar Membro:**
```json
POST /api/Membros
{
  "codigo": "MEM001",
  "nome": "João Silva",
  "cpf": "12345678901",
  "rg": "MG1234567",
  "dataNascimento": "1990-01-15",
  "email": "joao.silva@email.com",
  "celular": "(31) 98765-4321",
  "logradouro": "Rua das Flores",
  "numero": "123",
  "bairro": "Centro",
  "cidade": "Belo Horizonte",
  "estado": "MG",
  "cep": "30000-000"
}
```

## 🗃️ Modelo de Dados

### Entidades Principais

- **Membro**: Dados cadastrais completos
- **Plano**: Tipos de planos disponíveis
- **MembroPlano**: Relacionamento membro-plano (histórico)
- **Mensalidade**: Mensalidades geradas
- **Recibo**: Comprovantes de pagamento
- **ReciboItem**: Itens dos recibos
- **ProgramaFidelidade**: Pontos do membro
- **HistoricoPontos**: Movimentações de pontos
- **Recompensa**: Catálogo de recompensas
- **Resgate**: Resgates realizados

### Relacionamentos

```
Membro (1) ─────< (N) MembroPlano >(N) ───── (1) Plano
  │                                              │
  ├──< (N) Mensalidade >(N) ───────────────────┘
  │          │
  ├──< (N) Recibo
  │          └──< (N) ReciboItem >(N) ── Mensalidade
  │
  ├──< (1) ProgramaFidelidade
  │
  ├──< (N) HistoricoPontos >(N) ── Mensalidade
  │
  └──< (N) Resgate >(N) ────────── (1) Recompensa
```

## 🎨 Padrões Implementados

### Design Patterns

- ✅ **Repository Pattern**: Abstração de acesso a dados
- ✅ **Unit of Work**: Gerenciamento de transações
- ✅ **Result Pattern**: Retorno padronizado de operações
- ✅ **Dependency Injection**: Inversão de controle
- ✅ **Factory Pattern**: Criação de Value Objects

### SOLID Principles

- ✅ **S**ingle Responsibility Principle
- ✅ **O**pen/Closed Principle
- ✅ **L**iskov Substitution Principle
- ✅ **I**nterface Segregation Principle
- ✅ **D**ependency Inversion Principle

### Validações

- ✅ Validação de CPF com algoritmo oficial
- ✅ Validação de Email com regex
- ✅ Guard Clauses nas entidades
- ✅ FluentValidation nos DTOs
- ✅ Validações de negócio nos serviços

## 🧪 Testes

```bash
# Executar testes unitários (quando implementados)
dotnet test
```

## 📝 Migrations

```bash
# Criar nova migration
dotnet ef migrations add NomeDaMigration --project SistemaGestaoMembros.Infrastructure --startup-project SistemaGestaoMembros.API

# Aplicar migrations
dotnet ef database update --project SistemaGestaoMembros.Infrastructure --startup-project SistemaGestaoMembros.API

# Reverter migration
dotnet ef database update PreviousMigration --project SistemaGestaoMembros.Infrastructure --startup-project SistemaGestaoMembros.API

# Remover última migration
dotnet ef migrations remove --project SistemaGestaoMembros.Infrastructure --startup-project SistemaGestaoMembros.API
```

## 🤝 Contribuindo

Contribuições são bem-vindas! Sinta-se à vontade para:

1. Fazer fork do projeto
2. Criar uma branch para sua feature (`git checkout -b feature/MinhaFeature`)
3. Commit suas mudanças (`git commit -m 'Adiciona MinhaFeature'`)
4. Push para a branch (`git push origin feature/MinhaFeature`)
5. Abrir um Pull Request

## 📄 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

## 👨‍💻 Autor

Desenvolvido com ❤️ seguindo as melhores práticas de Clean Architecture e SOLID

---

⭐ Se este projeto foi útil para você, considere dar uma estrela!
