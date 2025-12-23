# language: pt-BR
Funcionalidade: Processamento de Pagamentos
  Como um sistema de faturamento
  Eu quero processar pagamentos via Mercado Pago
  Para garantir que as ordens sejam pagas antes da execução

  Contexto:
    Dado que eu sou um usuário autenticado com role "Admin"

  Cenário: Iniciar pagamento via Mercado Pago
    Dado que existe um orçamento aprovado
    Quando eu inicio o pagamento via Mercado Pago
    Então a resposta deve ter status code 201
    E o pagamento deve ser criado com status "Pending"
    E um QR Code para pagamento deve ser gerado

  Cenário: Receber confirmação de pagamento via webhook
    Dado que existe um pagamento pendente
    Quando o Mercado Pago envia uma notificação de pagamento aprovado
    Então o pagamento deve ser atualizado para status "Approved"
    E um evento "PaymentApproved" deve ser publicado

  Cenário: Listar pagamentos de um orçamento
    Dado que existe um orçamento com pagamentos
    Quando eu listo os pagamentos do orçamento
    Então a resposta deve ter status code 200
    E a lista de pagamentos não deve estar vazia

  Cenário: Buscar pagamento por ID
    Dado que existe um pagamento cadastrado
    Quando eu busco o pagamento pelo seu ID
    Então a resposta deve ter status code 200
    E os dados do pagamento devem ser retornados

  Cenário: Webhook com idempotência
    Dado que existe um pagamento pendente
    E que o webhook já foi processado com o mesmo Idempotency-Key
    Quando o Mercado Pago envia a mesma notificação novamente
    Então a resposta deve ter status code 200
    E o pagamento não deve ser processado novamente

  Cenário: Pagamento recusado via webhook
    Dado que existe um pagamento pendente
    Quando o Mercado Pago envia uma notificação de pagamento recusado
    Então o pagamento deve ser atualizado para status "Rejected"
    E um evento "PaymentRejected" deve ser publicado

