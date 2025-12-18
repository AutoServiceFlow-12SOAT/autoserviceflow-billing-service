using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.Enums;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class BudgetEdgeCaseTests
{
    [Fact]
    public void Create_EmptyClientId_ShouldThrowException()
    {
        var act = () => Budget.Create(
            Guid.NewGuid(), "OS-001", Guid.Empty, "João", "joao@email.com",
            Guid.NewGuid(), "Carro", DateTime.UtcNow);

        act.Should().Throw<ArgumentException>().WithMessage("*cliente*vazio*");
    }

    [Fact]
    public void Create_EmptyClientName_ShouldThrowException()
    {
        var act = () => Budget.Create(
            Guid.NewGuid(), "OS-001", Guid.NewGuid(), "", "joao@email.com",
            Guid.NewGuid(), "Carro", DateTime.UtcNow);

        act.Should().Throw<ArgumentException>().WithMessage("*cliente*vazio*");
    }

    [Fact]
    public void Create_EmptyOrderCode_ShouldThrowException()
    {
        var act = () => Budget.Create(
            Guid.NewGuid(), "", Guid.NewGuid(), "João", "joao@email.com",
            Guid.NewGuid(), "Carro", DateTime.UtcNow);

        act.Should().Throw<ArgumentException>().WithMessage("*ordem*vazio*");
    }

    [Fact]
    public void MarkAsExpired_PendingBudget_ShouldChangeStatus()
    {
        var budget = CreateValidBudget();
        budget.MarkAsExpired();
        budget.Status.Should().Be(BudgetStatus.Expired);
    }

    [Fact]
    public void MarkAsExpired_ApprovedBudget_ShouldNotChangeStatus()
    {
        var budget = CreateValidBudgetWithItems();
        budget.Approve(DateTime.UtcNow);
        budget.MarkAsExpired();
        budget.Status.Should().Be(BudgetStatus.Approved);
    }

    [Fact]
    public void UpdateNotes_ShouldUpdateNotes()
    {
        var budget = CreateValidBudget();
        budget.UpdateNotes("Nova observação");
        budget.Notes.Should().Be("Nova observação");
    }

    [Fact]
    public void UpdateNotes_Null_ShouldSetEmpty()
    {
        var budget = CreateValidBudget();
        budget.UpdateNotes(null!);
        budget.Notes.Should().BeEmpty();
    }

    [Fact]
    public void Approve_ExpiredBudget_ShouldThrowException()
    {
        var budget = Budget.Create(
            Guid.NewGuid(), "OS-001", Guid.NewGuid(), "João", "joao@email.com",
            Guid.NewGuid(), "Carro", DateTime.UtcNow.AddDays(-10));
        budget.AddService("Serviço", "", 100m);

        var act = () => budget.Approve(DateTime.UtcNow);
        act.Should().Throw<InvalidOperationException>().WithMessage("*expirou*");
    }

    [Fact]
    public void Reject_AlreadyRejected_ShouldThrowException()
    {
        var budget = CreateValidBudget();
        budget.Reject(DateTime.UtcNow, "Motivo");

        var act = () => budget.Reject(DateTime.UtcNow, "Outro motivo");
        act.Should().Throw<InvalidOperationException>().WithMessage("*pendentes*");
    }

    private static Budget CreateValidBudget() => Budget.Create(
        Guid.NewGuid(), "OS-001", Guid.NewGuid(), "João", "joao@email.com",
        Guid.NewGuid(), "Carro", DateTime.UtcNow);

    private static Budget CreateValidBudgetWithItems()
    {
        var budget = CreateValidBudget();
        budget.AddService("Serviço", "", 100m);
        return budget;
    }
}
