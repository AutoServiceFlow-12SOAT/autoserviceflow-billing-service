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
        BddTestAuthHandler.Reset();
        BddTestAuthHandler.IsAuthenticated = true;
        BddTestAuthHandler.CurrentRole = role;
        BddTestAuthHandler.CurrentCpf = null;
    }

    [Given(@"que eu sou um cliente autenticado com CPF ""(.*)""")]
    public void DadoQueEuSouUmClienteAutenticadoComCpf(string cpf)
    {
        BddTestAuthHandler.Reset();
        BddTestAuthHandler.IsAuthenticated = true;
        BddTestAuthHandler.CurrentRole = "Client";
        BddTestAuthHandler.CurrentCpf = cpf.Replace(".", "").Replace("-", "");
    }

    [Given(@"que eu não estou autenticado")]
    public void DadoQueEuNaoEstouAutenticado()
    {
        BddTestAuthHandler.Reset();
        BddTestAuthHandler.IsAuthenticated = false;
        BddTestAuthHandler.CurrentRole = null;
    }

    [Then(@"a resposta deve ter status code (\d+)")]
    public void EntaoARespostaDeveTerStatusCode(int statusCode)
    {
        var response = _scenarioContext.Get<HttpResponseMessage>("Response");
        ((int)response.StatusCode).Should().Be(statusCode);
    }

    [Then(@"a resposta deve indicar acesso autorizado")]
    public void EntaoARespostaDeveIndicarAcessoAutorizado()
    {
        var response = _scenarioContext.Get<HttpResponseMessage>("Response");
        var statusCode = (int)response.StatusCode;
        statusCode.Should().NotBe(401, "usuário deveria estar autenticado");
        statusCode.Should().NotBe(403, "usuário deveria ter permissão");
    }

    protected HttpClient GetClient()
    {
        return _scenarioContext.Get<HttpClient>("HttpClient");
    }
}

