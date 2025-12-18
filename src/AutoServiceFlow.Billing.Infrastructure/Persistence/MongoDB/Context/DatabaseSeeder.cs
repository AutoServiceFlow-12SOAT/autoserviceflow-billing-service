using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Entities.PaymentEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace AutoServiceFlow.Billing.Infrastructure.Persistence.MongoDB.Context;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<MongoDbContext>();
        var logger = serviceProvider.GetRequiredService<ILogger<MongoDbContext>>();

        try
        {
            var budgetCount = await context.Budgets.CountDocumentsAsync(_ => true);
            if (budgetCount > 0)
            {
                logger.LogInformation("Database already seeded with {Count} budgets", budgetCount);
                return;
            }

            var nowUtc = DateTime.UtcNow;

            var budgets = CreateSampleBudgets(nowUtc);
            await context.Budgets.InsertManyAsync(budgets);
            logger.LogInformation("Seeded {Count} budgets", budgets.Count);

            var payments = CreateSamplePayments(budgets, nowUtc);
            await context.Payments.InsertManyAsync(payments);
            logger.LogInformation("Seeded {Count} payments", payments.Count);

            logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private static List<Budget> CreateSampleBudgets(DateTime nowUtc)
    {
        var budgets = new List<Budget>();

        var budget1 = Budget.Create(
            Guid.NewGuid(),
            "OS-20251214-001",
            Guid.NewGuid(),
            "João Silva",
            "joao.silva@email.com",
            Guid.NewGuid(),
            "Toyota Corolla 2022 - ABC-1234",
            nowUtc);
        budget1.AddService("Troca de Óleo", "Óleo sintético 5W30", 120.00m);
        budget1.AddPart("Filtro de Óleo", "Original Toyota", 1, 45.00m);
        budget1.AddPart("Óleo Motor 5W30", "4 litros", 4, 42.00m);
        budgets.Add(budget1);

        var budget2 = Budget.Create(
            Guid.NewGuid(),
            "OS-20251214-002",
            Guid.NewGuid(),
            "Maria Santos",
            "maria.santos@email.com",
            Guid.NewGuid(),
            "Honda Civic 2021 - XYZ-5678",
            nowUtc);
        budget2.AddService("Alinhamento e Balanceamento", "Completo", 150.00m);
        budget2.AddService("Revisão de Freios", "Dianteiro e traseiro", 200.00m);
        budget2.AddPart("Pastilha de Freio Dianteira", "Original Honda", 1, 189.90m);
        budget2.Approve(nowUtc);
        budgets.Add(budget2);

        var budget3 = Budget.Create(
            Guid.NewGuid(),
            "OS-20251214-003",
            Guid.NewGuid(),
            "Carlos Oliveira",
            "carlos.oliveira@email.com",
            Guid.NewGuid(),
            "Volkswagen Golf 2023 - DEF-9012",
            nowUtc.AddDays(-2));
        budget3.AddService("Revisão Completa", "Revisão 30.000 km", 450.00m);
        budget3.AddPart("Filtro de Ar", "Original VW", 1, 85.00m);
        budget3.AddPart("Filtro de Combustível", "Original VW", 1, 120.00m);
        budget3.AddPart("Vela de Ignição", "NGK", 4, 32.00m);
        budget3.Reject(nowUtc.AddDays(-1), "Cliente optou por realizar serviço em outra oficina");
        budgets.Add(budget3);

        var budget4 = Budget.Create(
            Guid.NewGuid(),
            "OS-20251214-004",
            Guid.NewGuid(),
            "Ana Paula Lima",
            "ana.lima@email.com",
            Guid.NewGuid(),
            "Ford Focus 2020 - GHI-3456",
            nowUtc);
        budget4.AddService("Diagnóstico Eletrônico", "Scanner completo", 100.00m);
        budgets.Add(budget4);

        return budgets;
    }

    private static List<Payment> CreateSamplePayments(List<Budget> budgets, DateTime nowUtc)
    {
        var payments = new List<Payment>();

        var approvedBudget = budgets.FirstOrDefault(b => b.Status == BudgetStatus.Approved);
        if (approvedBudget is not null)
        {
            var payment = Payment.Create(
                approvedBudget.Id,
                approvedBudget.Code.Value,
                approvedBudget.OrderId,
                approvedBudget.OrderCode,
                approvedBudget.ClientId,
                approvedBudget.ClientName,
                approvedBudget.TotalAmount.Amount,
                PaymentMethod.Pix,
                nowUtc);
            payment.SetExternalPaymentInfo("mp_" + Guid.NewGuid().ToString("N")[..12], "https://mercadopago.com.br/checkout/v1/redirect");
            payment.MarkAsApproved(nowUtc);
            payments.Add(payment);
        }

        return payments;
    }
}

