namespace AutoServiceFlow.Billing.Application.Services;

public interface IWebhookSignatureValidator
{
    bool ValidateMercadoPagoSignature(string signature, string requestId, string dataId, string timestamp);
}

