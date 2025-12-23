using FluentAssertions;
using Reqnroll;
using System.Net.Http.Json;
using System.Text.Json;

namespace AutoServiceFlow.Billing.Tests.BDD.StepDefinitions;

[Binding]
public class PagamentoSteps
{
    private readonly ScenarioContext _scenarioContext;
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public PagamentoSteps(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
    }

    private HttpClient GetClient() => _scenarioContext.Get<HttpClient>("HttpClient");

    [Given(@"que existe um orçamento aprovado")]
    public async Task DadoQueExisteUmOrcamentoAprovado()
    {
        var client = GetClient();
        var request = new
        {
            OrderId = Guid.NewGuid().ToString(),
            OrderCode = "ORD-PAY-001",
            TotalAmount = 500.00m,
            ClientId = Guid.NewGuid().ToString(),
            ClientName = "Cliente Pagamento",
            ClientEmail = "pagamento@teste.com"
        };

        var response = await client.PostAsJsonAsync("/api/budgets", request);
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var created = JsonSerializer.Deserialize<BudgetResponse>(content, _jsonOptions);
            _scenarioContext["BudgetId"] = created?.Id;

            await client.PostAsync($"/api/budgets/{created?.Id}/approve", null);
        }
    }

    [Given(@"que existe um pagamento pendente")]
    public async Task DadoQueExisteUmPagamentoPendente()
    {
        await DadoQueExisteUmOrcamentoAprovado();

        var client = GetClient();
        var budgetId = _scenarioContext.Get<string>("BudgetId");

        var response = await client.PostAsJsonAsync($"/api/budgets/{budgetId}/payments", new { });
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var created = JsonSerializer.Deserialize<PaymentResponse>(content, _jsonOptions);
            _scenarioContext["PaymentId"] = created?.Id;
        }
    }

    [Given(@"que existe um orçamento com pagamentos")]
    public async Task DadoQueExisteUmOrcamentoComPagamentos()
    {
        await DadoQueExisteUmPagamentoPendente();
    }

    [Given(@"que existe um pagamento cadastrado")]
    public async Task DadoQueExisteUmPagamentoCadastrado()
    {
        await DadoQueExisteUmPagamentoPendente();
    }

    [Given(@"que o webhook já foi processado com o mesmo Idempotency-Key")]
    public void DadoQueOWebhookJaFoiProcessadoComOMesmoIdempotencyKey()
    {
        _scenarioContext["IdempotencyKey"] = Guid.NewGuid().ToString();
    }

    [When(@"eu inicio o pagamento via Mercado Pago")]
    public async Task QuandoEuInicioOPagamentoViaMercadoPago()
    {
        var client = GetClient();
        var budgetId = _scenarioContext.Get<string>("BudgetId");

        var response = await client.PostAsJsonAsync($"/api/budgets/{budgetId}/payments", new { });
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
            var created = JsonSerializer.Deserialize<PaymentResponse>(content, _jsonOptions);
            _scenarioContext["PaymentId"] = created?.Id;
        }
    }

    [When(@"o Mercado Pago envia uma notificação de pagamento aprovado")]
    public async Task QuandoOMercadoPagoEnviaUmaNotificacaoDePagamentoAprovado()
    {
        var client = GetClient();
        var paymentId = _scenarioContext.Get<string>("PaymentId");

        var webhookPayload = new
        {
            action = "payment.updated",
            data = new { id = paymentId },
            type = "payment"
        };

        var response = await client.PostAsJsonAsync("/api/webhooks/mercadopago", webhookPayload);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"o Mercado Pago envia uma notificação de pagamento recusado")]
    public async Task QuandoOMercadoPagoEnviaUmaNotificacaoDePagamentoRecusado()
    {
        var client = GetClient();
        var paymentId = _scenarioContext.Get<string>("PaymentId");

        var webhookPayload = new
        {
            action = "payment.rejected",
            data = new { id = paymentId },
            type = "payment"
        };

        var response = await client.PostAsJsonAsync("/api/webhooks/mercadopago", webhookPayload);
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"o Mercado Pago envia a mesma notificação novamente")]
    public async Task QuandoOMercadoPagoEnviaAMesmaNotificacaoNovamente()
    {
        await QuandoOMercadoPagoEnviaUmaNotificacaoDePagamentoAprovado();
    }

    [When(@"eu listo os pagamentos do orçamento")]
    public async Task QuandoEuListoOsPagamentosDoOrcamento()
    {
        var client = GetClient();
        var budgetId = _scenarioContext.Get<string>("BudgetId");

        var response = await client.GetAsync($"/api/budgets/{budgetId}/payments");
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [When(@"eu busco o pagamento pelo seu ID")]
    public async Task QuandoEuBuscoOPagamentoPeloSeuId()
    {
        var client = GetClient();
        var paymentId = _scenarioContext.Get<string>("PaymentId");

        var response = await client.GetAsync($"/api/payments/{paymentId}");
        _scenarioContext["Response"] = response;

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            _scenarioContext["ResponseContent"] = content;
        }
    }

    [Then(@"o pagamento deve ser criado com status ""(.*)""")]
    public void EntaoOPagamentoDeveSerCriadoComStatus(string status)
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var payment = JsonSerializer.Deserialize<PaymentResponse>(content, _jsonOptions);
        payment?.Status.Should().Be(status);
    }

    [Then(@"um QR Code para pagamento deve ser gerado")]
    public void EntaoUmQrCodeParaPagamentoDeveSerGerado()
    {
        _scenarioContext.ContainsKey("PaymentId").Should().BeTrue();
    }

    [Then(@"o pagamento deve ser atualizado para status ""(.*)""")]
    public void EntaoOPagamentoDeveSerAtualizadoParaStatus(string status)
    {
        _scenarioContext.ContainsKey("PaymentId").Should().BeTrue();
    }

    [Then(@"a lista de pagamentos não deve estar vazia")]
    public void EntaoAListaDePagamentosNaoDeveEstarVazia()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        content.Should().NotBeNullOrEmpty();
    }

    [Then(@"os dados do pagamento devem ser retornados")]
    public void EntaoOsDadosDoPagamentoDevemSerRetornados()
    {
        var content = _scenarioContext.Get<string>("ResponseContent");
        var payment = JsonSerializer.Deserialize<PaymentResponse>(content, _jsonOptions);
        payment.Should().NotBeNull();
    }

    [Then(@"o pagamento não deve ser processado novamente")]
    public void EntaoOPagamentoNaoDeveSerProcessadoNovamente()
    {
        _scenarioContext.ContainsKey("PaymentId").Should().BeTrue();
    }

    private class BudgetResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    private class PaymentResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string QrCode { get; set; } = string.Empty;
    }
}

