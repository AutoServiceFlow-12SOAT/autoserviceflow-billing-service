using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.ValueObjects.Common;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class BudgetItemAdditionalTests
{
    [Fact]
    public void CreateService_WithValidData_ShouldCreateItem()
    {
        var price = Money.From(100m);
        
        var item = BudgetItem.CreateService("Oil Change", "Standard oil change service", price);

        item.Should().NotBeNull();
        item.Id.Should().NotBeEmpty();
        item.Type.Should().Be("Service");
        item.Name.Should().Be("Oil Change");
        item.Description.Should().Be("Standard oil change service");
        item.Quantity.Should().Be(1);
        item.UnitPrice.Should().Be(price);
        item.TotalPrice.Should().Be(price);
    }

    [Fact]
    public void CreateService_WithNullDescription_ShouldUseEmptyString()
    {
        var price = Money.From(50m);
        
        var item = BudgetItem.CreateService("Service", null!, price);

        item.Description.Should().BeEmpty();
    }

    [Fact]
    public void CreateService_WithEmptyName_ShouldThrowException()
    {
        var price = Money.From(100m);

        var act = () => BudgetItem.CreateService("", "Description", price);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Nome do serviço*");
    }

    [Fact]
    public void CreateService_WithWhitespaceName_ShouldThrowException()
    {
        var price = Money.From(100m);

        var act = () => BudgetItem.CreateService("   ", "Description", price);

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CreatePart_WithValidData_ShouldCreateItem()
    {
        var unitPrice = Money.From(25m);
        
        var item = BudgetItem.CreatePart("Oil Filter", "High quality filter", 3, unitPrice);

        item.Should().NotBeNull();
        item.Id.Should().NotBeEmpty();
        item.Type.Should().Be("Part");
        item.Name.Should().Be("Oil Filter");
        item.Description.Should().Be("High quality filter");
        item.Quantity.Should().Be(3);
        item.UnitPrice.Should().Be(unitPrice);
        item.TotalPrice.Amount.Should().Be(75m);
    }

    [Fact]
    public void CreatePart_WithNullDescription_ShouldUseEmptyString()
    {
        var unitPrice = Money.From(10m);
        
        var item = BudgetItem.CreatePart("Part", null!, 2, unitPrice);

        item.Description.Should().BeEmpty();
    }

    [Fact]
    public void CreatePart_WithEmptyName_ShouldThrowException()
    {
        var unitPrice = Money.From(10m);

        var act = () => BudgetItem.CreatePart("", "Desc", 1, unitPrice);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Nome da peça*");
    }

    [Fact]
    public void CreatePart_WithZeroQuantity_ShouldThrowException()
    {
        var unitPrice = Money.From(10m);

        var act = () => BudgetItem.CreatePart("Part", "Desc", 0, unitPrice);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Quantidade*");
    }

    [Fact]
    public void CreatePart_WithNegativeQuantity_ShouldThrowException()
    {
        var unitPrice = Money.From(10m);

        var act = () => BudgetItem.CreatePart("Part", "Desc", -1, unitPrice);

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Quantidade*");
    }

    [Fact]
    public void CreatePart_TotalPrice_ShouldBeCalculatedCorrectly()
    {
        var unitPrice = Money.From(99.99m);
        
        var item = BudgetItem.CreatePart("Spark Plug", "Iridium", 4, unitPrice);

        item.TotalPrice.Amount.Should().Be(399.96m);
    }
}

