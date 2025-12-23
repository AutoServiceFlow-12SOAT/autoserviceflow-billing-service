# language: pt-BR
Funcionalidade: Validações de Pagamentos
  Como um administrador ou técnico
  Eu quero que as validações de pagamentos funcionem corretamente
  Para garantir dados consistentes

  Cenário: Usuário não autenticado não pode acessar pagamentos
    Dado que eu não estou autenticado
    Quando eu tento listar todos os pagamentos
    Então a resposta deve ter status code 401

