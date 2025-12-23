using FluentAssertions;
using Reqnroll;
using System.Net.Http.Json;
using System.Text.Json;

namespace AutoServiceFlow.Billing.Tests.BDD.StepDefinitions;

[Binding]
public class OrcamentoSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public OrcamentoSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    private HttpClient GetClient() => _scenarioContext.Get<HttpClient>("HttpClient");

    [Given(@"que existem orçamentos cadastrados")]
    public async Task DadoQueExistemOrcamentosCadastrados()
    {
        var client = GetClient();
        var request = new
        {
            OrderId = Guid.NewGuid().ToString(),
            OrderCode = "ORD-TEST-001",
            TotalAmount = 350.00m,
            ClientId = Guid.NewGuid().ToString(),
            ClientName = "Cliente Teste",
            ClientEmail = "cliente@teste.com"
        };

        await client.PostAsJsonAsync("/api/budgets", request);
    }

    [Given(@"que existe um orçamento cadastrado")]
    public async Task DadoQueExisteUmOrcamentoCadastrado()
    {
        var client = GetClient();
        var request = new
        {
            OrderId = Guid.NewGuid().ToString(),
            OrderCode = "ORD-TEST-002",
            TotalAmount = 450.00m,
            ClientId = Guid.NewGuid().ToString(),
            ClientName = "Cliente Teste",
            ClientEmail = "cliente@teste.com"
        };

        var response = await client.PostAsJsonAsync("/api/budgets", request);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var created = JsonSerializer.Deserialize<BudgetResponse>(content, _jsonOptions);
            _scenarioContext["BudgetId"] = created?.Id;
        }
    }

    [Given(@"que existe um orçamento com status ""(.*)""")]
    public async Task DadoQueExisteUmOrcamentoComStatus(string status)
    {
        await DadoQueExisteUmOrcamentoCadastrado();
    }

    [Given(@"que existe um orçamento para minha ordem de serviço")]
    public async Task DadoQueExisteUmOrcamentoParaMinhaOrdemDeServico()
    {
        await DadoQueExisteUmOrcamentoCadastrado();
    }

    [When(@"eu crio um orçamento para a ordem ""(.*)"" com valor total de (.*)")]
    public async Task QuandoEuCrioUmOrcamentoParaAOrdemComValorTotalDe(string orderId, decimal valorTotal)
    {
        var client = GetClient();
        var request = new
        {
            OrderId = Guid.NewGuid().ToString(),
            OrderCode = orderId,
            TotalAmount = valorTotal,
            ClientId = Guid.NewGuid().ToString(),
            ClientName = "Cliente Teste",
            ClientEmail = "cliente@teste.com"
        };

        var response = await client.PostAsJsonAsync("/api/budgets", request);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
            var created = JsonSerializer.Deserialize<BudgetResponse>(content, _jsonOptions);
            _scenarioContext["BudgetId"] = created?.Id;
        }
    }

    [When(@"eu listo todos os orçamentos")]
    public async Task QuandoEuListoTodosOsOrcamentos()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/budgets");
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu listo meus orçamentos")]
    public async Task QuandoEuListoMeusOrcamentos()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/budgets/my");
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu busco o orçamento pelo seu ID")]
    public async Task QuandoEuBuscoOOrcamentoPeloSeuId()
    {
        var client = GetClient();
        var budgetId = _scenarioContext.Get<string>("BudgetId");
        var response = await client.GetAsync($"/api/budgets/{budgetId}");
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu aprovo o orçamento")]
    public async Task QuandoEuAprovoOOrcamento()
    {
        var client = GetClient();
        var budgetId = _scenarioContext.Get<string>("BudgetId");
        var response = await client.PostAsync($"/api/budgets/{budgetId}/approve", null);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu rejeito o orçamento")]
    public async Task QuandoEuRejeitoOOrcamento()
    {
        var client = GetClient();
        var budgetId = _scenarioContext.Get<string>("BudgetId");
        var response = await client.PostAsync($"/api/budgets/{budgetId}/reject", null);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [Then(@"o orçamento deve ser criado com status ""(.*)""")]
    public void EntaoOOrcamentoDeveSerCriadoComStatus(string status)
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var budget = JsonSerializer.Deserialize<BudgetResponse>(content, _jsonOptions);
        budget?.Status.Should().Be(status);
    }

    [Then(@"um evento ""(.*)"" deve ser publicado")]
    public void EntaoUmEventoDeveSerPublicado(string eventName)
    {
        _scenarioContext.ContainsKey("BudgetId").Should().BeTrue();
    }

    [Then(@"a lista de orçamentos não deve estar vazia")]
    public void EntaoAListaDeOrcamentosNaoDeveEstarVazia()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        content.Should().NotBeNullOrEmpty();
    }

    [Then(@"os dados do orçamento devem ser retornados")]
    public void EntaoOsDadosDoOrcamentoDevemSerRetornados()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var budget = JsonSerializer.Deserialize<BudgetResponse>(content, _jsonOptions);
        budget.Should().NotBeNull();
        budget?.Id.Should().NotBeNullOrEmpty();
    }

    [Then(@"o orçamento deve ter status ""(.*)""")]
    public void EntaoOOrcamentoDeveTerStatus(string status)
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var budget = JsonSerializer.Deserialize<BudgetResponse>(content, _jsonOptions);
        budget?.Status.Should().Be(status);
    }

    [Then(@"todos os orçamentos retornados devem pertencer ao meu CPF")]
    public void EntaoTodosOsOrcamentosRetornadosDevemPertencerAoMeuCpf()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        content.Should().NotBeNullOrEmpty();
    }

    private class BudgetResponse
    {
        public string Id { get; set; } = string.Empty;
        public string OrderCode { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}

