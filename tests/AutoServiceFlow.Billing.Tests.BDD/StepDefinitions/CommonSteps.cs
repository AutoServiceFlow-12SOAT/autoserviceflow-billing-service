using AutoServiceFlow.Billing.Tests.BDD.Hooks;
using FluentAssertions;
using Reqnroll;
using System.Net;

namespace AutoServiceFlow.Billing.Tests.BDD.StepDefinitions;

[Binding]
public class CommonSteps
{
    private readonly ScenarioContext _scenarioContext;

    public CommonSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    [Given(@"que eu sou um usuário autenticado com role ""(.*)""")]
    public void DadoQueEuSouUmUsuarioAutenticadoComRole(string role)
    {
        BddTestAuthHandler.IsAuthenticated = true;
        BddTestAuthHandler.CurrentRole = role;
        BddTestAuthHandler.CurrentCpf = null;
    }

    [Given(@"que eu sou um cliente autenticado com CPF ""(.*)""")]
    public void DadoQueEuSouUmClienteAutenticadoComCpf(string cpf)
    {
        BddTestAuthHandler.IsAuthenticated = true;
        BddTestAuthHandler.CurrentRole = "Client";
        BddTestAuthHandler.CurrentCpf = cpf.Replace(".", "").Replace("-", "");
    }

    [Given(@"que eu não estou autenticado")]
    public void DadoQueEuNaoEstouAutenticado()
    {
        BddTestAuthHandler.IsAuthenticated = false;
        BddTestAuthHandler.CurrentRole = null;
    }

    [Then(@"a resposta deve ter status code (.*)")]
    public void EntaoARespostaDeveTerStatusCode(int statusCode)
    {
        var response = _scenarioContext.Get<HttpResponseMessage>("Response");
        ((int)response.StatusCode).Should().Be(statusCode);
    }

    [Then(@"a resposta deve ter status code 201")]
    public void EntaoARespostaDeveTerStatusCode201()
    {
        var response = _scenarioContext.Get<HttpResponseMessage>("Response");
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Then(@"a resposta deve ter status code 200")]
    public void EntaoARespostaDeveTerStatusCode200()
    {
        var response = _scenarioContext.Get<HttpResponseMessage>("Response");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Then(@"a resposta deve ter status code 400")]
    public void EntaoARespostaDeveTerStatusCode400()
    {
        var response = _scenarioContext.Get<HttpResponseMessage>("Response");
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Then(@"a resposta deve ter status code 401")]
    public void EntaoARespostaDeveTerStatusCode401()
    {
        var response = _scenarioContext.Get<HttpResponseMessage>("Response");
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    protected HttpClient GetClient()
    {
        return _scenarioContext.Get<HttpClient>("HttpClient");
    }
}

