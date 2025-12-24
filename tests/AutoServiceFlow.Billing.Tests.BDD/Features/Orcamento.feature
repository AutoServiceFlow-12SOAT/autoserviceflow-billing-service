# language: pt-BR
Funcionalidade: Validações de Orçamentos
  Como um administrador ou técnico
  Eu quero que as validações de orçamentos funcionem corretamente
  Para garantir dados consistentes e segurança

  Cenário: Usuário não autenticado não pode acessar orçamentos
    Dado que eu não estou autenticado
    Quando eu tento listar todos os orçamentos
    Então a resposta deve ter status code 401

  Cenário: Cliente não pode listar todos os orçamentos
    Dado que eu sou um usuário autenticado com role "Client"
    Quando eu listo os orçamentos com paginação
    Então a resposta deve ter status code 403

  Cenário: Requisição de orçamento requer dados válidos
    Dado que eu sou um usuário autenticado com role "Admin"
    Quando eu tento criar um orçamento sem informar a ordem
    Então a resposta deve ter status code 400

  Cenário: Admin pode acessar endpoint de orçamentos
    Dado que eu sou um usuário autenticado com role "Admin"
    Quando eu listo os orçamentos com paginação
    Então a resposta deve indicar acesso autorizado

  Cenário: Técnico pode acessar endpoint de orçamentos
    Dado que eu sou um usuário autenticado com role "Technician"
    Quando eu listo os orçamentos com paginação
    Então a resposta deve indicar acesso autorizado

  Cenário: Cliente não pode criar orçamentos
    Dado que eu sou um usuário autenticado com role "Client"
    Quando eu tento criar um orçamento sem informar a ordem
    Então a resposta deve ter status code 403

