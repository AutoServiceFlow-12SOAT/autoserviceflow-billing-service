# language: pt-BR
Funcionalidade: Gerenciamento de Orçamentos
  Como um administrador ou técnico
  Eu quero gerenciar orçamentos
  Para controlar os custos das ordens de serviço

  Contexto:
    Dado que eu sou um usuário autenticado com role "Admin"

  Cenário: Criar um novo orçamento
    Quando eu crio um orçamento para a ordem "ORD-001" com valor total de 500.00
    Então a resposta deve ter status code 201
    E o orçamento deve ser criado com status "Pending"
    E um evento "BudgetGenerated" deve ser publicado

  Cenário: Listar todos os orçamentos
    Dado que existem orçamentos cadastrados
    Quando eu listo todos os orçamentos
    Então a resposta deve ter status code 200
    E a lista de orçamentos não deve estar vazia

  Cenário: Buscar orçamento por ID
    Dado que existe um orçamento cadastrado
    Quando eu busco o orçamento pelo seu ID
    Então a resposta deve ter status code 200
    E os dados do orçamento devem ser retornados

  Cenário: Aprovar um orçamento
    Dado que existe um orçamento com status "Pending"
    Quando eu aprovo o orçamento
    Então a resposta deve ter status code 200
    E o orçamento deve ter status "Approved"

  Cenário: Rejeitar um orçamento
    Dado que existe um orçamento com status "Pending"
    Quando eu rejeito o orçamento
    Então a resposta deve ter status code 200
    E o orçamento deve ter status "Rejected"

  Cenário: Cliente pode visualizar apenas seus orçamentos
    Dado que eu sou um cliente autenticado com CPF "529.982.247-25"
    E que existe um orçamento para minha ordem de serviço
    Quando eu listo meus orçamentos
    Então a resposta deve ter status code 200
    E todos os orçamentos retornados devem pertencer ao meu CPF

