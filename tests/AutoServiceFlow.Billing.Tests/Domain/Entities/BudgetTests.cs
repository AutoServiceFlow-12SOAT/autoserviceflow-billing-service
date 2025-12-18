using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class BudgetTests
{
    [Fact]
    public void Create_ValidData_ShouldCreateBudget()
    {
        var budget = Budget.Create(
            Guid.NewGuid(),
            "OS-001",
            Guid.NewGuid(),
            "João Silva",
            "joao@email.com",
            Guid.NewGuid(),
            "Toyota Corolla 2022",
            DateTime.UtcNow);

        budget.Should().NotBeNull();
        budget.Status.Should().Be(BudgetStatus.Pending);
        budget.Code.Should().NotBeNull();
    }

    [Fact]
    public void Create_EmptyOrderId_ShouldThrowException()
    {
        var act = () => Budget.Create(
            Guid.Empty,
            "OS-001",
            Guid.NewGuid(),
            "João",
            "joao@email.com",
            Guid.NewGuid(),
            "Carro",
            DateTime.UtcNow);

        act.Should().Throw<ArgumentException>().WithMessage("*ordem*vazio*");
    }

    [Fact]
    public void AddService_ShouldAddItemAndRecalculateTotal()
    {
        var budget = CreateValidBudget();
        budget.AddService("Troca de Óleo", "Óleo 5W30", 80.00m);

        budget.Items.Should().HaveCount(1);
        budget.TotalAmount.Amount.Should().Be(80.00m);
    }

    [Fact]
    public void AddPart_ShouldAddItemAndRecalculateTotal()
    {
        var budget = CreateValidBudget();
        budget.AddPart("Filtro de Óleo", "Original", 2, 35.00m);

        budget.Items.Should().HaveCount(1);
        budget.TotalAmount.Amount.Should().Be(70.00m);
    }

    [Fact]
    public void AddMultipleItems_ShouldRecalculateTotalCorrectly()
    {
        var budget = CreateValidBudget();
        budget.AddService("Troca de Óleo", "", 80.00m);
        budget.AddPart("Filtro", "", 2, 35.00m);

        budget.Items.Should().HaveCount(2);
        budget.TotalAmount.Amount.Should().Be(150.00m);
    }

    [Fact]
    public void Approve_PendingBudgetWithItems_ShouldChangeStatus()
    {
        var budget = CreateValidBudgetWithItems();
        var nowUtc = DateTime.UtcNow;

        budget.Approve(nowUtc);

        budget.Status.Should().Be(BudgetStatus.Approved);
        budget.ApprovedAt.Should().Be(nowUtc);
    }

    [Fact]
    public void Approve_AlreadyApproved_ShouldThrowException()
    {
        var budget = CreateValidBudgetWithItems();
        budget.Approve(DateTime.UtcNow);

        var act = () => budget.Approve(DateTime.UtcNow);
        act.Should().Throw<InvalidOperationException>().WithMessage("*pendentes*");
    }

    [Fact]
    public void Approve_WithoutItems_ShouldThrowException()
    {
        var budget = CreateValidBudget();

        var act = () => budget.Approve(DateTime.UtcNow);
        act.Should().Throw<InvalidOperationException>().WithMessage("*sem itens*");
    }

    [Fact]
    public void Approve_BelowMinimumAmount_ShouldThrowException()
    {
        var budget = CreateValidBudget();
        budget.AddService("Serviço pequeno", "", 5.00m);

        var act = () => budget.Approve(DateTime.UtcNow);
        act.Should().Throw<InvalidOperationException>().WithMessage("*mínimo*");
    }

    [Fact]
    public void Reject_PendingBudget_ShouldChangeStatus()
    {
        var budget = CreateValidBudget();

        budget.Reject(DateTime.UtcNow, "Preço muito alto");

        budget.Status.Should().Be(BudgetStatus.Rejected);
        budget.Notes.Should().Be("Preço muito alto");
    }

    [Fact]
    public void Cancel_PendingBudget_ShouldChangeStatus()
    {
        var budget = CreateValidBudget();

        budget.Cancel();

        budget.Status.Should().Be(BudgetStatus.Cancelled);
    }

    [Fact]
    public void Cancel_ApprovedBudget_ShouldThrowException()
    {
        var budget = CreateValidBudgetWithItems();
        budget.Approve(DateTime.UtcNow);

        var act = () => budget.Cancel();
        act.Should().Throw<InvalidOperationException>().WithMessage("*cancelar*aprovado*");
    }

    [Fact]
    public void AddItem_ToNonPendingBudget_ShouldThrowException()
    {
        var budget = CreateValidBudgetWithItems();
        budget.Approve(DateTime.UtcNow);

        var act = () => budget.AddService("Serviço", "", 100);
        act.Should().Throw<InvalidOperationException>().WithMessage("*pendente*");
    }

    [Fact]
    public void AddItem_ExceedingMaxAmount_ShouldThrowException()
    {
        var budget = CreateValidBudget();

        var act = () => budget.AddService("Serviço caro", "", 600_000m);
        act.Should().Throw<InvalidOperationException>().WithMessage("*exceder*");
    }

    private static Budget CreateValidBudget() => Budget.Create(
        Guid.NewGuid(),
        "OS-001",
        Guid.NewGuid(),
        "João Silva",
        "joao@email.com",
        Guid.NewGuid(),
        "Toyota Corolla 2022",
        DateTime.UtcNow);

    private static Budget CreateValidBudgetWithItems()
    {
        var budget = CreateValidBudget();
        budget.AddService("Troca de Óleo", "Óleo 5W30", 100.00m);
        return budget;
    }
}
