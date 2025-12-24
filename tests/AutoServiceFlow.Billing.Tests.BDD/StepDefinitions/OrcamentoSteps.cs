using AutoServiceFlow.Billing.Tests.BDD.Hooks;
using Reqnroll;
using System.Net.Http.Json;

namespace AutoServiceFlow.Billing.Tests.BDD.StepDefinitions;

[Binding]
public class OrcamentoSteps
{
    private readonly ScenarioContext _scenarioContext;

    public OrcamentoSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    private HttpClient GetClient() => _scenarioContext.Get<HttpClient>("HttpClient");

    [When(@"eu listo os orçamentos com paginação")]
    public async Task QuandoEuListoOsOrcamentosComPaginacao()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/budgets/?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }

    [When(@"eu tento listar todos os orçamentos")]
    public async Task QuandoEuTentoListarTodosOsOrcamentos()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/budgets?page=1&pageSize=10");
        _scenarioContext["Response"] = response;
    }


    [When(@"eu tento criar um orçamento sem informar a ordem")]
    public async Task QuandoEuTentoCriarUmOrcamentoSemInformarAOrdem()
    {
        var client = GetClient();
        var request = new { };
        var response = await client.PostAsJsonAsync("/api/budgets", request);
        _scenarioContext["Response"] = response;
    }

}
