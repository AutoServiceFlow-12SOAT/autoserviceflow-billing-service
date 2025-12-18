# 💳 AutoServiceFlow - Billing Service

> **Microsserviço de Faturamento e Pagamentos**  
> Tech Challenge FIAP - Fase 4

## 📋 Descrição

O **Billing Service** é o microsserviço responsável pela gestão financeira do sistema. Gerencia orçamentos, aprovações, pagamentos e integração com gateways de pagamento (Mercado Pago).

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture** com as seguintes camadas:

```
┌─────────────────────────────────────────────────────┐
│                    API Layer                        │
│  (Endpoints, Middlewares, Idempotency)              │
└─────────────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────┐
│              Application Layer                       │
│  (Use Cases, Handlers, Validators, Services)        │
└─────────────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────┐
│                Domain Layer                          │
│  (Entities, Value Objects, Business Rules)          │
└─────────────────────────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────┐
│            Infrastructure Layer                      │
│  (MongoDB Repositories, Audit Service)              │
└─────────────────────────────────────────────────────┘
```

## 🛠️ Tecnologias

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| .NET | 9.0 | Framework principal |
| MongoDB.Driver | 2.x | Driver para MongoDB |
| MongoDB | 7+ | Banco de dados NoSQL |
| MediatR | 12.x | Padrão Mediator (CQRS) |
| FluentValidation | 11.x | Validação de DTOs |
| Swagger/OpenAPI | 6.x | Documentação da API |

## 📁 Estrutura do Projeto

```
autoserviceflow-billing-service/
├── src/
│   ├── AutoServiceFlow.Billing.Api/          # API Layer
│   │   ├── Configurations/                   # Extensões de configuração
│   │   ├── Endpoints/                        # Minimal APIs
│   │   │   ├── Budgets/                      # Endpoints de orçamentos
│   │   │   ├── Payments/                     # Endpoints de pagamentos
│   │   │   └── Webhooks/                     # Webhooks (Mercado Pago)
│   │   ├── Middlewares/                      # Idempotency Middleware
│   │   ├── ExceptionHandlers/               # Tratamento global de erros
│   │   └── Program.cs                       # Entry point
│   │
│   ├── AutoServiceFlow.Billing.Application/  # Application Layer
│   │   ├── Behaviors/                        # MediatR Behaviors
│   │   ├── Services/                         # Interfaces de serviços
│   │   └── UseCases/                         # Commands/Queries Handlers
│   │       ├── Budgets/                      # Use cases de orçamentos
│   │       └── Payments/                     # Use cases de pagamentos
│   │
│   ├── AutoServiceFlow.Billing.Application.Contracts/ # DTOs
│   │   └── DTOs/
│   │       ├── BudgetDTOs/                   # DTOs de orçamentos
│   │       └── PaymentDTOs/                  # DTOs de pagamentos
│   │
│   ├── AutoServiceFlow.Billing.Domain/       # Domain Layer
│   │   ├── Entities/
│   │   │   ├── BudgetEntities/              # Budget, BudgetItem
│   │   │   ├── PaymentEntities/             # Payment
│   │   │   ├── AuditEntities/               # AuditLog
│   │   │   └── IdempotencyEntities/         # IdempotencyKey
│   │   ├── ValueObjects/                     # Money, BudgetCode, etc.
│   │   ├── Enums/                            # BudgetStatus, PaymentStatus
│   │   ├── Constants/                        # Business Rules
│   │   └── Interfaces/                       # Contratos de repositórios
│   │
│   └── AutoServiceFlow.Billing.Infrastructure/ # Infrastructure Layer
│       ├── Persistence/
│       │   └── MongoDB/                      # Repositories MongoDB
│       └── Services/                         # AuditService, Validators
│
├── tests/
│   └── AutoServiceFlow.Billing.Tests/        # Testes unitários e integração
│
├── k8s/                                      # Manifests Kubernetes
├── Dockerfile                                # Build da imagem
├── docker-compose.yml                        # Ambiente local
└── AutoServiceFlow.Billing.sln               # Solution file
```

## 🚀 Como Executar

### Pré-requisitos

- .NET 9.0 SDK
- Docker (para MongoDB)
- Visual Studio 2022 / VS Code / Rider

### Ambiente Local

```bash
# 1. Subir o MongoDB
docker-compose up -d

# 2. Executar a API
dotnet run --project src/AutoServiceFlow.Billing.Api
```

A API estará disponível em: `https://localhost:5002`

### Swagger

Acesse a documentação interativa em: `https://localhost:5002/swagger`

## 📡 Endpoints

### Orçamentos (`/api/budgets`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/budgets` | Listar orçamentos (paginado) |
| GET | `/api/budgets/{id}` | Buscar orçamento por ID |
| GET | `/api/budgets/order/{orderId}` | Buscar por ordem de serviço |
| POST | `/api/budgets` | Criar novo orçamento |
| POST | `/api/budgets/{id}/items` | Adicionar item ao orçamento |
| POST | `/api/budgets/{id}/approve` | Aprovar orçamento |
| POST | `/api/budgets/{id}/reject` | Rejeitar orçamento |

### Pagamentos (`/api/payments`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/payments` | Listar pagamentos (paginado) |
| GET | `/api/payments/{id}` | Buscar pagamento por ID |
| GET | `/api/payments/order/{orderId}` | Buscar por ordem de serviço |
| POST | `/api/payments` | Criar novo pagamento |
| POST | `/api/payments/{id}/process` | Processar pagamento |

### Webhooks (`/api/webhooks`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | `/api/webhooks/mercadopago` | Webhook Mercado Pago |

## 🔐 Idempotência

O serviço implementa **idempotência** para operações POST críticas:

```http
POST /api/payments
X-Idempotency-Key: 550e8400-e29b-41d4-a716-446655440000
Content-Type: application/json

{
  "orderId": "...",
  "amount": 1500.00,
  "method": "CreditCard"
}
```

A mesma requisição com a mesma `X-Idempotency-Key` retornará o resultado original, evitando duplicação.

## 🧪 Testes

### Executar Testes

```bash
# Rodar todos os testes
dotnet test

# Rodar com cobertura
dotnet test --collect:"XPlat Code Coverage" --settings coverlet.runsettings

# Testes de integração (requer Docker)
dotnet test --filter "Category=Integration"
```

### Cobertura Atual

| Métrica | Valor |
|---------|-------|
| **Cobertura Total** | 92.5% ✅ |
| **Testes Unitários** | 459 |
| **Testes de Integração** | 32 (com Testcontainers.MongoDb) |

### Tipos de Testes

- **Unitários**: Entidades, Value Objects, Handlers, Validators, Services
- **Integração**: Repositories com `Testcontainers.MongoDb`

## 🔧 Configuração

### Variáveis de Ambiente

| Variável | Descrição | Padrão |
|----------|-----------|--------|
| `MongoDB__ConnectionString` | String de conexão MongoDB | - |
| `MongoDB__DatabaseName` | Nome do banco de dados | autoserviceflow_billing |
| `MercadoPago__WebhookSecret` | Secret para validar webhooks | - |
| `ASPNETCORE_ENVIRONMENT` | Ambiente | Development |

### appsettings.json

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "autoserviceflow_billing"
  },
  "MercadoPago": {
    "WebhookSecret": "your-secret-here"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

## 🐳 Docker

### Build da Imagem

```bash
docker build -t autoserviceflow-billing-service .
```

### Executar Container

```bash
docker run -p 5002:8080 \
  -e MongoDB__ConnectionString="mongodb://host.docker.internal:27017" \
  autoserviceflow-billing-service
```

## 📊 Diagrama de Entidades

```
┌─────────────────────────────────────────────────────────────────┐
│                          Budget                                  │
│                                                                  │
│  - Id (Guid)                                                    │
│  - Code (BudgetCode)           ┌─────────────────────────────┐  │
│  - OrderId (Guid)              │        BudgetItem           │  │
│  - ClientName (string)    ────▶│  - Description              │  │
│  - VehicleDescription          │  - Quantity                 │  │
│  - Status (BudgetStatus)       │  - UnitPrice (Money)        │  │
│  - Items (List<BudgetItem>)    │  - TotalPrice (Money)       │  │
│  - TotalValue (Money)          └─────────────────────────────┘  │
│  - CreatedAt                                                    │
│  - ExpiresAt                                                    │
│  - ApprovedAt / RejectedAt                                      │
└─────────────────────────────────────────────────────────────────┘
                    │
                    │ (após aprovação)
                    ▼
┌─────────────────────────────────────────────────────────────────┐
│                          Payment                                 │
│                                                                  │
│  - Id (Guid)                                                    │
│  - Code (PaymentCode)                                           │
│  - BudgetId (Guid)                                              │
│  - OrderId (Guid)                                               │
│  - Amount (Money)                                               │
│  - Method (PaymentMethod)                                       │
│  - Status (PaymentStatus)                                       │
│  - ExternalPaymentId (integração MP)                            │
│  - CreatedAt                                                    │
│  - PaidAt                                                       │
└─────────────────────────────────────────────────────────────────┘
```

## 📈 Fluxo de Negócio

```
┌──────────────┐     ┌──────────────┐     ┌──────────────┐     ┌──────────────┐
│   Receber    │────▶│   Aprovar    │────▶│   Gerar      │────▶│   Confirmar  │
│  Orçamento   │     │  Orçamento   │     │  Pagamento   │     │  Pagamento   │
│              │     │              │     │              │     │  (Webhook)   │
│  Draft       │     │  Approved    │     │  Pending     │     │  Paid        │
└──────────────┘     └──────────────┘     └──────────────┘     └──────────────┘
       │                    │
       ▼                    ▼
┌──────────────┐     ┌──────────────┐
│   Expirar    │     │   Rejeitar   │
│  Orçamento   │     │  Orçamento   │
│              │     │              │
│  Expired     │     │  Rejected    │
└──────────────┘     └──────────────┘
```

## 📝 Licença

Este projeto faz parte do Tech Challenge FIAP - Pós-Tech Software Architecture.

---

**Autor:** Rafael Henrique Barbosa Pereira (RM366243)  
**Instituição:** FIAP - Pós-Tech Software Architecture  
**Fase:** 4 - Arquitetura de Microsserviços

