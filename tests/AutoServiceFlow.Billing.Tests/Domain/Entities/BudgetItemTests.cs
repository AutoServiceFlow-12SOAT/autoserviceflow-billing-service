using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.ValueObjects.Common;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class BudgetItemTests
{
    [Fact]
    public void CreateService_ValidData_ShouldCreateItem()
    {
        var item = BudgetItem.CreateService("Troca de Óleo", "Óleo sintético", Money.From(80));

        item.Type.Should().Be("Service");
        item.Name.Should().Be("Troca de Óleo");
        item.Quantity.Should().Be(1);
        item.TotalPrice.Amount.Should().Be(80);
    }

    [Fact]
    public void CreateService_EmptyName_ShouldThrowException()
    {
        var act = () => BudgetItem.CreateService("", "Descrição", Money.From(80));
        act.Should().Throw<ArgumentException>().WithMessage("*serviço*vazio*");
    }

    [Fact]
    public void CreatePart_ValidData_ShouldCreateItem()
    {
        var item = BudgetItem.CreatePart("Filtro de Óleo", "Original", 3, Money.From(35));

        item.Type.Should().Be("Part");
        item.Name.Should().Be("Filtro de Óleo");
        item.Quantity.Should().Be(3);
        item.TotalPrice.Amount.Should().Be(105);
    }

    [Fact]
    public void CreatePart_ZeroQuantity_ShouldThrowException()
    {
        var act = () => BudgetItem.CreatePart("Filtro", "", 0, Money.From(35));
        act.Should().Throw<ArgumentException>().WithMessage("*Quantidade*zero*");
    }

    [Fact]
    public void CreatePart_EmptyName_ShouldThrowException()
    {
        var act = () => BudgetItem.CreatePart("", "", 1, Money.From(35));
        act.Should().Throw<ArgumentException>().WithMessage("*peça*vazio*");
    }
}

