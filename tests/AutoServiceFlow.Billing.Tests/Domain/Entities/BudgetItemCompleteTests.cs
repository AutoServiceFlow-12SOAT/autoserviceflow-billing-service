using AutoServiceFlow.Billing.Domain.Entities.BudgetEntities;
using AutoServiceFlow.Billing.Domain.ValueObjects.Common;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class BudgetItemCompleteTests
{
    [Fact]
    public void CreateService_WithNullDescription_ShouldUseEmptyString()
    {
        var item = BudgetItem.CreateService("Troca de Óleo", null!, Money.From(80));

        item.Description.Should().BeEmpty();
    }

    [Fact]
    public void CreateService_WithWhitespaceName_ShouldThrowException()
    {
        var act = () => BudgetItem.CreateService("   ", "Descrição", Money.From(80));
        act.Should().Throw<ArgumentException>().WithMessage("*serviço*vazio*");
    }

    [Fact]
    public void CreatePart_WithNullDescription_ShouldUseEmptyString()
    {
        var item = BudgetItem.CreatePart("Filtro de Óleo", null!, 2, Money.From(35));

        item.Description.Should().BeEmpty();
    }

    [Fact]
    public void CreatePart_WithWhitespaceName_ShouldThrowException()
    {
        var act = () => BudgetItem.CreatePart("   ", "", 1, Money.From(35));
        act.Should().Throw<ArgumentException>().WithMessage("*peça*vazio*");
    }

    [Fact]
    public void CreatePart_WithNegativeQuantity_ShouldThrowException()
    {
        var act = () => BudgetItem.CreatePart("Filtro", "", -1, Money.From(35));
        act.Should().Throw<ArgumentException>().WithMessage("*Quantidade*zero*");
    }

    [Fact]
    public void CreateService_ShouldHaveUniqueId()
    {
        var item1 = BudgetItem.CreateService("Serviço 1", "", Money.From(100));
        var item2 = BudgetItem.CreateService("Serviço 2", "", Money.From(200));

        item1.Id.Should().NotBe(item2.Id);
        item1.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void CreatePart_ShouldHaveUniqueId()
    {
        var item1 = BudgetItem.CreatePart("Peça 1", "", 1, Money.From(100));
        var item2 = BudgetItem.CreatePart("Peça 2", "", 2, Money.From(200));

        item1.Id.Should().NotBe(item2.Id);
        item1.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void CreatePart_TotalPrice_ShouldBeQuantityTimesUnitPrice()
    {
        var unitPrice = Money.From(50);
        var quantity = 5;
        var item = BudgetItem.CreatePart("Peça", "Descrição", quantity, unitPrice);

        item.TotalPrice.Amount.Should().Be(250); // 50 * 5
    }

    [Fact]
    public void CreateService_TotalPrice_ShouldEqualUnitPrice()
    {
        var price = Money.From(150);
        var item = BudgetItem.CreateService("Serviço", "Descrição", price);

        item.TotalPrice.Amount.Should().Be(150);
        item.UnitPrice.Amount.Should().Be(150);
    }

    [Fact]
    public void CreateService_Quantity_ShouldAlwaysBeOne()
    {
        var item = BudgetItem.CreateService("Serviço", "", Money.From(100));

        item.Quantity.Should().Be(1);
    }

    [Fact]
    public void CreatePart_WithLargeQuantity_ShouldCalculateCorrectTotal()
    {
        var item = BudgetItem.CreatePart("Parafusos", "", 100, Money.From(0.5m));

        item.TotalPrice.Amount.Should().Be(50);
    }
}

