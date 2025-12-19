# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [v1.1.0] - 2025-12-19

### 🔒 Security (RBAC)

- JWT Bearer Authentication integrado com auth-fn
- Políticas de autorização: AdminOnly, TechnicianOrAdmin, ClientOnly, Authenticated
- `CurrentUserService` para extrair claims do token
- Endpoints protegidos com `RequireAuthorization()`
- Webhook Mercado Pago mantido público com `AllowAnonymous()`

### 🏗️ Architecture

- `JwtAuthExtensions.cs` para configuração centralizada de JWT
- `ICurrentUserService` e `CurrentUserService` para injeção de contexto do usuário
- appsettings.json atualizado com configuração Jwt (SecretKey, Issuer, Audience)
- docker-compose.yml atualizado com variáveis JWT

---

## [v1.0.0] - 2025-12-18

### 🚀 Features

- Microsserviço de Orçamentos e Pagamentos
- 12 endpoints REST para gestão de budgets e payments
- Clean Architecture (Domain, Application, Application.Contracts, Infrastructure, Api)
- CQRS com MediatR para Commands e Queries
- Saga Pattern Coreografado com 2 consumers de eventos
- Idempotência com header X-Idempotency-Key obrigatório
- Auditoria completa de operações financeiras
- Estrutura pronta para integração com Mercado Pago

### 📡 Eventos Publicados

- `BudgetGeneratedEvent` - Quando um orçamento é criado
- `BudgetApprovedEvent` - Quando cliente aprova
- `BudgetRejectedEvent` - Quando cliente rejeita
- `PaymentConfirmedEvent` - Quando pagamento é confirmado
- `PaymentFailedEvent` - Quando pagamento falha
- `BudgetFailedEvent` - Quando geração de orçamento falha

### 📥 Eventos Consumidos

- `OrderCreatedEvent` - Gera orçamento automaticamente
- `OrderCancelledEvent` - Cancela orçamento/pagamento

### 🏗️ Infrastructure

- MongoDB como banco de dados (NoSQL)
- RabbitMQ + MassTransit para mensageria
- Docker + docker-compose para desenvolvimento local
- BsonClassMaps para serialização MongoDB

### 🔒 Security

- Idempotência obrigatória para operações financeiras
- Rate Limiting configurado
- WebhookSignatureValidator para validação de webhooks
- Regras de negócio (valor mínimo R$50, máximo R$50.000/item)

### 🧪 Tests

- 497 testes unitários passando
- 91.2% de cobertura de linhas
- Testes de integração com Testcontainers.MongoDb

### 📚 Documentation

- README.md com arquitetura e endpoints
- Swagger/OpenAPI integrado

---

[v1.0.0]: https://github.com/AutoServiceFlow-12SOAT/autoserviceflow-billing-service/releases/tag/v1.0.0

