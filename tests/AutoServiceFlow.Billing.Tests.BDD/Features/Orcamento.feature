# language: pt-BR
Funcionalidade: Validações de Orçamentos
  Como um administrador ou técnico
  Eu quero que as validações de orçamentos funcionem corretamente
  Para garantir dados consistentes

  Cenário: Usuário não autenticado não pode acessar orçamentos
    Dado que eu não estou autenticado
    Quando eu tento listar todos os orçamentos
    Então a resposta deve ter status code 401

  Cenário: Requisição de orçamento requer dados válidos
    Dado que eu sou um usuário autenticado com role "Admin"
    Quando eu tento criar um orçamento sem informar a ordem
    Então a resposta deve ter status code 400

