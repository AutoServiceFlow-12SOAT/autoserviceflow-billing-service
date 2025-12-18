using AutoServiceFlow.Billing.Domain.Constants;
using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class BudgetBusinessRulesTests
{
    [Fact]
    public void AddItem_ExceedingMaxItemAmount_ShouldThrowException()
    {
        var budget = CreateValidBudget();
        var itemAmount = BusinessRules.MaxSingleItemAmount + 1;

        var act = () => budget.AddService("Serviço caro", "", itemAmount);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*exceder*");
    }

    [Fact]
    public void AddItem_AtMaxItemAmount_ShouldSucceed()
    {
        var budget = CreateValidBudget();

        var act = () => budget.AddService("Serviço caro", "", BusinessRules.MaxSingleItemAmount);

        act.Should().NotThrow();
        budget.TotalAmount.Amount.Should().Be(BusinessRules.MaxSingleItemAmount);
    }

    [Fact]
    public void AddItem_ExceedingMaxBudgetAmount_ShouldThrowAndRollback()
    {
        var budget = CreateValidBudget();
        for (int i = 0; i < 5; i++)
        {
            budget.AddService($"Serviço {i}", "", BusinessRules.MaxSingleItemAmount);
        }

        var act = () => budget.AddService("Serviço extra", "", BusinessRules.MaxSingleItemAmount);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*exceder*");
        budget.Items.Should().HaveCount(5);
        budget.TotalAmount.Amount.Should().Be(BusinessRules.MaxSingleItemAmount * 5);
    }

    [Fact]
    public void AddItem_ExceedingMaxItems_ShouldThrowException()
    {
        var budget = CreateValidBudget();
        
        for (int i = 0; i < BusinessRules.MaxItemsPerBudget; i++)
        {
            budget.AddService($"Serviço {i}", "", 1m);
        }

        var act = () => budget.AddService("Serviço extra", "", 1m);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*100 itens*");
    }

    [Fact]
    public void Approve_BelowMinAmount_ShouldThrowException()
    {
        var budget = CreateValidBudget();
        budget.AddService("Serviço barato", "", BusinessRules.MinBudgetAmount - 1);

        var act = () => budget.Approve(DateTime.UtcNow);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*mínimo*");
    }

    [Fact]
    public void Approve_AtMinAmount_ShouldSucceed()
    {
        var budget = CreateValidBudget();
        budget.AddService("Serviço", "", BusinessRules.MinBudgetAmount);

        var act = () => budget.Approve(DateTime.UtcNow);

        act.Should().NotThrow();
    }

    [Fact]
    public void Approve_WithoutItems_ShouldThrowException()
    {
        var budget = CreateValidBudget();

        var act = () => budget.Approve(DateTime.UtcNow);

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*sem itens*");
    }

    [Fact]
    public void IsExpired_BeforeExpirationDate_ShouldReturnFalse()
    {
        var budget = CreateValidBudget();

        budget.IsExpired().Should().BeFalse();
    }

    [Fact]
    public void ExpiresAt_ShouldBe7DaysAfterCreation()
    {
        var now = DateTime.UtcNow;
        var budget = Budget.Create(
            Guid.NewGuid(), "OS-001", Guid.NewGuid(), "João", "joao@email.com",
            Guid.NewGuid(), "Carro", now);

        budget.ExpiresAt.Should().BeCloseTo(now.AddDays(7), TimeSpan.FromSeconds(1));
    }

    private static Budget CreateValidBudget() => Budget.Create(
        Guid.NewGuid(), "OS-001", Guid.NewGuid(), "João", "joao@email.com",
        Guid.NewGuid(), "Carro", DateTime.UtcNow);
}

