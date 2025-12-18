namespace AutoServiceFlow.Billing.Domain.Constants;

public static class BusinessRules
{
    public const decimal MaxBudgetAmount = 500_000m;
    
    public const decimal MinBudgetAmount = 10m;
    
    public const decimal MaxSingleItemAmount = 100_000m;
    
    public const int MaxItemsPerBudget = 100;
    
    public const int BudgetExpirationDays = 7;
    
    public const int MaxPaymentRetries = 3;
    
    public const decimal MinPaymentAmount = 1m;
    
    public static class ErrorMessages
    {
        public const string BudgetAmountExceeded = "O valor total do orçamento não pode exceder R$ 500.000,00.";
        public const string BudgetAmountTooLow = "O valor mínimo do orçamento é R$ 10,00.";
        public const string ItemAmountExceeded = "O valor de um item não pode exceder R$ 100.000,00.";
        public const string MaxItemsExceeded = "O orçamento não pode ter mais de 100 itens.";
        public const string BudgetExpired = "Este orçamento expirou e não pode mais ser aprovado.";
        public const string PaymentAmountTooLow = "O valor mínimo para pagamento é R$ 1,00.";
    }
}

