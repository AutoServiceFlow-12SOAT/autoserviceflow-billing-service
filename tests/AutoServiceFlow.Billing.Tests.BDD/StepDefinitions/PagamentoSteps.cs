using AutoServiceFlow.Billing.Tests.BDD.Hooks;
using FluentAssertions;
using Reqnroll;
using System.Net.Http.Json;

namespace AutoServiceFlow.Billing.Tests.BDD.StepDefinitions;

[Binding]
public class PagamentoSteps
{
    private readonly ScenarioContext _scenarioContext;

    public PagamentoSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    private HttpClient GetClient() => _scenarioContext.Get<HttpClient>("HttpClient");

    [When(@"eu listo os pagamentos com paginação")]
    public async Task QuandoEuListoOsPagamentosComPaginacao()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/payments?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu tento listar todos os pagamentos")]
    public async Task QuandoEuTentoListarTodosOsPagamentos()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/payments?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu busco um pagamento com ID ""(.*)""")]
    public async Task QuandoEuBuscoUmPagamentoComId(string id)
    {
        var client = GetClient();
        var response = await client.GetAsync($"/api/payments/{id}");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu busco pagamentos pela ordem ""(.*)""")]
    public async Task QuandoEuBuscoPagamentosPelaOrdem(string orderId)
    {
        var client = GetClient();
        var response = await client.GetAsync($"/api/payments/order/{orderId}?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu tento criar um pagamento sem informar o orçamento")]
    public async Task QuandoEuTentoCriarUmPagamentoSemInformarOOrcamento()
    {
        var client = GetClient();
        var request = new { PaymentMethod = "pix" };
        var response = await client.PostAsJsonAsync("/api/payments", request);
        _scenarioContext["Response"] = response;
    }
}
