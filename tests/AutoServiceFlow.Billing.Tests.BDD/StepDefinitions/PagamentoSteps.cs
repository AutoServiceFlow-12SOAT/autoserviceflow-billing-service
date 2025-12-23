using AutoServiceFlow.Billing.Tests.BDD.Hooks;
using FluentAssertions;
using Reqnroll;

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

    [When(@"eu tento listar todos os pagamentos")]
    public async Task QuandoEuTentoListarTodosOsPagamentos()
    {
        var client = GetClient();
        var response = await client.GetAsync("/api/payments");
        _scenarioContext["Response"] = response;
    }
}
