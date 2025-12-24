# language: pt-BR
Funcionalidade: Validações de Pagamentos
  Como um administrador ou técnico
  Eu quero que as validações de pagamentos funcionem corretamente
  Para garantir dados consistentes e segurança

  Cenário: Usuário não autenticado não pode acessar pagamentos
    Dado que eu não estou autenticado
    Quando eu tento listar todos os pagamentos
    Então a resposta deve ter status code 401

  Cenário: Cliente não pode listar todos os pagamentos
    Dado que eu sou um usuário autenticado com role "Client"
    Quando eu listo os pagamentos com paginação
    Então a resposta deve ter status code 403

  Cenário: Requisição de pagamento requer dados válidos
    Dado que eu sou um usuário autenticado com role "Admin"
    Quando eu tento criar um pagamento sem informar o orçamento
    Então a resposta deve ter status code 400

  Cenário: Admin pode acessar endpoint de pagamentos
    Dado que eu sou um usuário autenticado com role "Admin"
    Quando eu listo os pagamentos com paginação
    Então a resposta deve indicar acesso autorizado

  Cenário: Técnico pode acessar endpoint de pagamentos
    Dado que eu sou um usuário autenticado com role "Technician"
    Quando eu listo os pagamentos com paginação
    Então a resposta deve indicar acesso autorizado

  Cenário: Cliente não pode criar pagamentos
    Dado que eu sou um usuário autenticado com role "Client"
    Quando eu tento criar um pagamento sem informar o orçamento
    Então a resposta deve ter status code 403

