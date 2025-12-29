# AutoServiceFlow - Billing Service

> **Microsserviço de Faturamento e Pagamentos**  
> Tech Challenge FIAP - Fase 4 | Pós-Tech Software Architecture

[![.NET 9.0](https://img.shields.io/badge/.NET-9.0-512BD4)](https://dotnet.microsoft.com/)
[![Docker](https://img.shields.io/badge/Docker-Container-2496ED)](https://www.docker.com/)
[![Clean Architecture](https://img.shields.io/badge/Architecture-Clean-00ADD8)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
[![MongoDB](https://img.shields.io/badge/MongoDB-7.0-47A248)](https://www.mongodb.com/)

[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=AutoServiceFlow-12SOAT_autoserviceflow-billing-service&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=AutoServiceFlow-12SOAT_autoserviceflow-billing-service)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=AutoServiceFlow-12SOAT_autoserviceflow-billing-service&metric=coverage)](https://sonarcloud.io/summary/new_code?id=AutoServiceFlow-12SOAT_autoserviceflow-billing-service)
[![Security Rating](https://sonarcloud.io/api/project_badges/measure?project=AutoServiceFlow-12SOAT_autoserviceflow-billing-service&metric=security_rating)](https://sonarcloud.io/summary/new_code?id=AutoServiceFlow-12SOAT_autoserviceflow-billing-service)
[![Reliability Rating](https://sonarcloud.io/api/project_badges/measure?project=AutoServiceFlow-12SOAT_autoserviceflow-billing-service&metric=reliability_rating)](https://sonarcloud.io/summary/new_code?id=AutoServiceFlow-12SOAT_autoserviceflow-billing-service)
[![Maintainability Rating](https://sonarcloud.io/api/project_badges/measure?project=AutoServiceFlow-12SOAT_autoserviceflow-billing-service&metric=sqale_rating)](https://sonarcloud.io/summary/new_code?id=AutoServiceFlow-12SOAT_autoserviceflow-billing-service)

## 📋 Descrição

O **Billing Service** é o microsserviço responsável pela gestão financeira do sistema. Gerencia orçamentos, aprovações, pagamentos e integração com gateways de pagamento (Mercado Pago), com suporte a **idempotência** para operações críticas.

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture**:

```mermaid
graph TB
    subgraph "API Layer"
        A[Endpoints]
        B[Idempotency Middleware]
        C[Exception Handlers]
    end
    
    subgraph "Application Layer"
        D[Use Cases]
        E[Handlers]
        F[Validators]
    end
    
    subgraph "Domain Layer"
        G[Entities]
        H[Value Objects]
        I[Business Rules]
    end
    
    subgraph "Infrastructure Layer"
        J[MongoDB Repositories]
        K[Audit Service]
        L[Messaging]
    end
    
    A --> D
    D --> G
    G --> J
    L --> M[RabbitMQ]
```

## 🔄 Saga Pattern - Fluxo de Eventos

Este serviço participa da **Saga Coreografada** como responsável pelo faturamento:

```mermaid
sequenceDiagram
    participant OS as OS Service
    participant B as Billing Service
    participant E as Execution Service
    participant MP as Mercado Pago
    
    OS->>B: OrderCreatedEvent
    Note over B: Gera orçamento automático
    B->>OS: BudgetGeneratedEvent
    
    rect rgb(200, 230, 200)
        Note over B: Cliente aprova orçamento
        B->>OS: BudgetApprovedEvent
        B->>E: BudgetApprovedEvent
    end
    
    MP->>B: Webhook (Pagamento)
    Note over B: Processa pagamento
    B->>OS: PaymentConfirmedEvent
    B->>E: PaymentConfirmedEvent
```

## 🛠️ Tecnologias

| Tecnologia | Versão | Descrição |
|------------|--------|-----------|
| .NET | 9.0 | Framework principal |
| MongoDB.Driver | 2.x | Driver para MongoDB |
| MongoDB | 7+ | Banco de dados NoSQL |
| MediatR | 12.x | Padrão Mediator (CQRS) |
| FluentValidation | 11.x | Validação de DTOs |
| MassTransit | 8.x | Message Broker abstraction |
| RabbitMQ | 3.x | Message Broker |
| Swagger/OpenAPI | 6.x | Documentação da API |
| Mercado Pago API | v1 | Gateway de Pagamentos |

## 🔒 Isolamento de Banco de Dados

> ⚠️ **Requisito:** "Nenhum serviço pode acessar diretamente o banco de outro serviço."

Este serviço acessa **exclusivamente** seu próprio banco MongoDB (`billing`). A comunicação com outros serviços (OS Service, Execution Service) é feita **apenas via RabbitMQ (eventos)**:

```mermaid
graph LR
    BILL[Billing Service] --> MONGO[(MongoDB<br/>billing)]
    BILL -.->|Eventos| RMQ[RabbitMQ]
    
    OS[OS Service] -.->|Eventos| RMQ
    EXEC[Execution Service] -.->|Eventos| RMQ
    
    style MONGO fill:#4db33d,color:#fff
    style RMQ fill:#ff6600,color:#fff
```

**Eventos publicados:** `BudgetGeneratedEvent`, `BudgetApprovedEvent`, `PaymentConfirmedEvent`  
**Eventos consumidos:** `OrderCreatedEvent`, `OrderCancelledEvent`

## 📁 Estrutura do Projeto

```
autoserviceflow-billing-service/
├── src/
│   ├── AutoServiceFlow.Billing.Api/          # API Layer
│   │   ├── Endpoints/                        # Minimal APIs
│   │   │   ├── Budgets/                      # Endpoints de orçamentos
│   │   │   ├── Payments/                     # Endpoints de pagamentos
│   │   │   └── Webhooks/                     # Webhooks (Mercado Pago)
│   │   ├── Middlewares/                      # Idempotency Middleware
│   │   └── Program.cs                        # Entry point
│   │
│   ├── AutoServiceFlow.Billing.Application/  # Application Layer
│   │   └── UseCases/                         # Commands/Queries Handlers
│   │
│   ├── AutoServiceFlow.Billing.Domain/       # Domain Layer
│   │   ├── Entities/                         # Budget, Payment, AuditLog
│   │   ├── ValueObjects/                     # Money, BudgetCode
│   │   └── Interfaces/                       # Contratos de repositórios
│   │
│   └── AutoServiceFlow.Billing.Infrastructure/ # Infrastructure Layer
│       ├── Persistence/MongoDB/              # Repositories MongoDB
│       └── Messaging/                        # Consumers RabbitMQ
│
└── tests/
    └── AutoServiceFlow.Billing.Tests/        # Testes unitários e integração
```

## 🚀 Como Executar

### Opção 1: Script Automático (Recomendado) ✨

Clone o repositório [autoserviceflow-docs](https://github.com/AutoServiceFlow-12SOAT/autoserviceflow-docs) e execute:

```bash
scripts/run-all.sh
```

Este script sobe toda a infraestrutura e todos os microsserviços automaticamente!

### Opção 2: Manual

#### Pré-requisitos
- .NET 9.0 SDK
- Docker (para MongoDB e RabbitMQ)

#### Passos

```bash
# 1. Subir infraestrutura (da pasta docs)
docker-compose -f docker-compose.infra.yml up -d

# 2. Executar a API
dotnet run --project src/AutoServiceFlow.Billing.Api
```

A API estará disponível em: `http://localhost:5045`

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
| POST | `/api/payments` | Criar novo pagamento |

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

## 📊 Diagrama de Entidades

```mermaid
erDiagram
    BUDGET ||--o{ BUDGET_ITEM : contains
    BUDGET ||--o| PAYMENT : generates
    
    BUDGET {
        guid Id PK
        string Code
        guid OrderId
        string ClientName
        string VehicleDescription
        enum Status
        decimal TotalValue
        datetime CreatedAt
        datetime ExpiresAt
    }
    
    BUDGET_ITEM {
        string Description
        int Quantity
        decimal UnitPrice
        decimal TotalPrice
    }
    
    PAYMENT {
        guid Id PK
        string Code
        guid BudgetId FK
        guid OrderId
        decimal Amount
        enum Method
        enum Status
        string ExternalPaymentId
        datetime PaidAt
    }
```

## 📈 Fluxo de Negócio

```mermaid
stateDiagram-v2
    [*] --> Draft: Orçamento criado
    Draft --> Approved: Cliente aprova
    Draft --> Rejected: Cliente rejeita
    Draft --> Expired: Tempo expirado
    
    Approved --> PaymentPending: Gera pagamento
    PaymentPending --> Paid: Webhook confirmado
    PaymentPending --> Failed: Pagamento falhou
```

## 📨 Eventos do Saga

### Eventos Publicados

| Evento | Quando |
|--------|--------|
| `BudgetGeneratedEvent` | Orçamento criado automaticamente |
| `BudgetApprovedEvent` | Cliente aprova orçamento |
| `BudgetRejectedEvent` | Cliente rejeita orçamento |
| `PaymentConfirmedEvent` | Pagamento confirmado via webhook |
| `PaymentFailedEvent` | Pagamento falhou |

### Eventos Consumidos

| Evento | Ação |
|--------|------|
| `OrderCreatedEvent` | Gera orçamento automático |
| `OrderCancelledEvent` | Cancela orçamento pendente |

## 🧪 Testes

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
| **Cobertura Total** | 91.2% ✅ |
| **Testes** | 497 |

## 💳 Integração Mercado Pago (OBRIGATÓRIA)

O Billing Service possui integração completa com o **Mercado Pago** para processamento de pagamentos, conforme **requisito obrigatório** do Tech Challenge:

### Fluxo de Pagamento

```mermaid
sequenceDiagram
    participant C as Cliente
    participant B as Billing Service
    participant MP as Mercado Pago API
    
    C->>B: POST /api/budgets/{id}/approve
    B->>B: Aprova orçamento
    B->>B: Cria Payment interno
    B->>MP: POST /v1/payments
    MP-->>B: {id, status, qr_code, ticket_url}
    B->>B: Salva ExternalId + PaymentUrl
    B-->>C: Payment com link MP
    
    Note over MP,B: Cliente realiza pagamento
    MP->>B: POST /api/webhooks/mercadopago
    B->>B: Valida assinatura HMAC
    B->>B: Atualiza status Payment
    B->>B: Publica PaymentConfirmedEvent
```

### Modos de Operação

| Modo | Quando | Comportamento |
|------|--------|---------------|
| **Simulado** | `AccessToken` vazio | Gera pagamentos fake para testes (atual) |
| **Sandbox** | Token de teste | Integração real em ambiente de testes |
| **Produção** | Token de produção | Pagamentos reais |

> ⚠️ **Nota:** Atualmente o sistema está configurado em **modo simulado** para fins de demonstração do Tech Challenge. Para ambiente de produção, configure o `MercadoPago__AccessToken` com uma chave válida obtida no [painel do Mercado Pago](https://www.mercadopago.com.br/developers).

### Métodos de Pagamento Suportados

- **PIX** - QR Code instantâneo
- **Cartão de Crédito** - Checkout Pro
- **Cartão de Débito** - Checkout Pro
- **Boleto Bancário** - Via BolBradesco

### Resposta de Aprovação

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "code": "PAY-2025-001",
  "budgetId": "...",
  "amount": 1500.00,
  "status": "Pending",
  "method": "Pix",
  "externalId": "123456789",
  "externalUrl": "https://www.mercadopago.com.br/checkout/v1/..."
}
```

## 🔧 Configuração

### Variáveis de Ambiente

| Variável | Descrição |
|----------|-----------|
| `MongoDB__ConnectionString` | String de conexão MongoDB |
| `MongoDB__DatabaseName` | Nome do banco de dados |
| `RabbitMQ__Host` | Host do RabbitMQ |
| `MercadoPago__AccessToken` | Token de acesso da API Mercado Pago |
| `MercadoPago__WebhookSecret` | Secret para validar webhooks |
| `MercadoPago__WebhookUrl` | URL pública para receber webhooks |
| `MercadoPago__Sandbox` | `true` para ambiente de testes |

## 🐳 Docker

```bash
docker build -t autoserviceflow-billing-service .
docker run -p 5045:8080 autoserviceflow-billing-service
```

## 📈 Health Checks

```
GET /health          # Health check geral
GET /health/ready    # Readiness (MongoDB + RabbitMQ)
GET /health/live     # Liveness
```

## 📊 Observabilidade

O serviço possui integração completa com **OpenTelemetry** e **Serilog** para observabilidade:

### OpenTelemetry (Traces + Metrics)

```mermaid
graph LR
    subgraph "Billing Service"
        A[HTTP Request] --> B[AspNetCore Instrumentation]
        B --> C[MongoDB Instrumentation]
        C --> D[HttpClient Instrumentation]
    end
    
    D --> E[OTLP Exporter]
    E --> F[New Relic]
```

**Instrumentações:**
- `AspNetCore` - Traces de requisições HTTP
- `MongoDB` - Traces de operações MongoDB
- `HttpClient` - Traces de chamadas externas (Mercado Pago)

**Métricas:**
- Runtime (.NET metrics)
- Process (CPU, Memory)
- ASP.NET Core (requests, latência)

### Serilog (Logs Estruturados)

```json
{
  "Timestamp": "2025-12-22T00:00:00Z",
  "Level": "Information",
  "MessageTemplate": "Budget {BudgetCode} approved",
  "Properties": {
    "BudgetCode": "BUD-2025-001",
    "Amount": 1500.00,
    "CorrelationId": "abc-123",
    "ServiceName": "billing-service"
  }
}
```

### Configuração

```bash
# Variáveis de ambiente para New Relic
NEW_RELIC_LICENSE_KEY=your-license-key

# Ou via appsettings.json
{
  "OpenTelemetry": {
    "Exporter": "otlp",
    "NewRelic": {
      "LicenseKey": "your-license-key"
    }
  }
}
```

### Dashboards New Relic

| Dashboard | Descrição |
|-----------|-----------|
| Visão Geral | Métricas agregadas dos 3 microsserviços |
| Billing Service | Métricas específicas deste serviço |
| Métricas de Negócio | Orçamentos, pagamentos, webhooks |
| SLOs & Health | SLOs de latência e erros |

---

**Autor:** Rafael Henrique Barbosa Pereira (RM366243)  
**Instituição:** FIAP - Pós-Tech Software Architecture  
**Fase:** 4 - Arquitetura de Microsserviços
