using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Application.Contracts.Dtos;

public class BudgetDtosTests
{
    [Fact]
    public void BudgetRequestDto_ShouldBeCreatedCorrectly()
    {
        var orderId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var vehicleId = Guid.NewGuid();
        var dto = new BudgetRequestDto(orderId, "ORD-001", clientId, "Carlos Silva", "carlos@email.com", vehicleId, "Honda Civic 2023");

        dto.OrderId.Should().Be(orderId);
        dto.OrderCode.Should().Be("ORD-001");
        dto.ClientId.Should().Be(clientId);
        dto.ClientName.Should().Be("Carlos Silva");
        dto.ClientEmail.Should().Be("carlos@email.com");
        dto.VehicleId.Should().Be(vehicleId);
        dto.VehicleDescription.Should().Be("Honda Civic 2023");
    }

    [Fact]
    public void BudgetRequestDto_WithSameValues_ShouldBeEqual()
    {
        var orderId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var vehicleId = Guid.NewGuid();
        var dto1 = new BudgetRequestDto(orderId, "ORD-001", clientId, "Carlos Silva", "carlos@email.com", vehicleId, "Honda Civic 2023");
        var dto2 = new BudgetRequestDto(orderId, "ORD-001", clientId, "Carlos Silva", "carlos@email.com", vehicleId, "Honda Civic 2023");

        dto1.Should().Be(dto2);
    }

    [Fact]
    public void AddBudgetItemDto_ShouldBeCreatedCorrectly()
    {
        var dto = new AddBudgetItemDto("Service", "Oil Change", "Complete oil change", 1, 150.00m);

        dto.Type.Should().Be("Service");
        dto.Name.Should().Be("Oil Change");
        dto.Description.Should().Be("Complete oil change");
        dto.Quantity.Should().Be(1);
        dto.UnitPrice.Should().Be(150.00m);
    }

    [Fact]
    public void ApproveBudgetDto_ShouldBeCreatedCorrectly()
    {
        var dto = new ApproveBudgetDto("CreditCard");

        dto.PaymentMethod.Should().Be("CreditCard");
    }

    [Fact]
    public void RejectBudgetDto_ShouldBeCreatedCorrectly()
    {
        var dto = new RejectBudgetDto("Price too high");

        dto.Reason.Should().Be("Price too high");
    }

    [Fact]
    public void BudgetItemDto_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var dto = new BudgetItemDto(id, "Service", "Oil Change", "Complete oil change", 1, 150.00m, 150.00m);

        dto.Id.Should().Be(id);
        dto.Type.Should().Be("Service");
        dto.Name.Should().Be("Oil Change");
        dto.Description.Should().Be("Complete oil change");
        dto.Quantity.Should().Be(1);
        dto.UnitPrice.Should().Be(150.00m);
        dto.TotalPrice.Should().Be(150.00m);
    }

    [Fact]
    public void BudgetListItemDto_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var expiresAt = DateTime.UtcNow.AddDays(30);
        var dto = new BudgetListItemDto(id, "BUD-001", "ORD-001", "Carlos Silva", "Honda Civic 2023", "Draft", 500.00m, createdAt, expiresAt);

        dto.Id.Should().Be(id);
        dto.Code.Should().Be("BUD-001");
        dto.OrderCode.Should().Be("ORD-001");
        dto.ClientName.Should().Be("Carlos Silva");
        dto.VehicleDescription.Should().Be("Honda Civic 2023");
        dto.Status.Should().Be("Draft");
        dto.TotalAmount.Should().Be(500.00m);
        dto.CreatedAt.Should().Be(createdAt);
        dto.ExpiresAt.Should().Be(expiresAt);
    }

    [Fact]
    public void BudgetListResponseDto_ShouldContainItems()
    {
        var createdAt = DateTime.UtcNow;
        var expiresAt = DateTime.UtcNow.AddDays(30);
        var items = new List<BudgetListItemDto>
        {
            new(Guid.NewGuid(), "BUD-001", "ORD-001", "Carlos Silva", "Honda Civic 2023", "Draft", 500.00m, createdAt, expiresAt),
            new(Guid.NewGuid(), "BUD-002", "ORD-002", "Maria Santos", "Toyota Corolla 2022", "Approved", 750.00m, createdAt, expiresAt)
        };
        var dto = new BudgetListResponseDto(items, 1, 10, 2, 1);

        dto.Items.Should().HaveCount(2);
        dto.TotalCount.Should().Be(2);
        dto.Page.Should().Be(1);
        dto.PageSize.Should().Be(10);
        dto.TotalPages.Should().Be(1);
    }
}
