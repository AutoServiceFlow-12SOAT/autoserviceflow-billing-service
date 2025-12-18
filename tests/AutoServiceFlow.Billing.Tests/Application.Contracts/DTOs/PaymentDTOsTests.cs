using AutoServiceFlow.Billing.Application.Contracts.DTOs.PaymentDTOs;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Application.Contracts.DTOs;

public class PaymentDTOsTests
{
    [Fact]
    public void PaymentRequestDTO_ShouldBeCreatedCorrectly()
    {
        var budgetId = Guid.NewGuid();
        var dto = new PaymentRequestDTO(budgetId, "CreditCard");

        dto.BudgetId.Should().Be(budgetId);
        dto.PaymentMethod.Should().Be("CreditCard");
    }

    [Fact]
    public void PaymentResponseDTO_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var budgetId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var processedAt = DateTime.UtcNow.AddMinutes(1);
        var completedAt = DateTime.UtcNow.AddMinutes(5);
        var dto = new PaymentResponseDTO(
            id, "PAY-001", budgetId, "BUD-001", orderId, "ORD-001", clientId, "Carlos Silva",
            500.00m, "Completed", "CreditCard", "ext-123", "https://payment.url", null,
            createdAt, processedAt, completedAt);

        dto.Id.Should().Be(id);
        dto.Code.Should().Be("PAY-001");
        dto.BudgetId.Should().Be(budgetId);
        dto.BudgetCode.Should().Be("BUD-001");
        dto.OrderId.Should().Be(orderId);
        dto.OrderCode.Should().Be("ORD-001");
        dto.ClientId.Should().Be(clientId);
        dto.ClientName.Should().Be("Carlos Silva");
        dto.Amount.Should().Be(500.00m);
        dto.Status.Should().Be("Completed");
        dto.Method.Should().Be("CreditCard");
        dto.ExternalId.Should().Be("ext-123");
        dto.ExternalUrl.Should().Be("https://payment.url");
        dto.FailureReason.Should().BeNull();
        dto.CreatedAt.Should().Be(createdAt);
        dto.ProcessedAt.Should().Be(processedAt);
        dto.CompletedAt.Should().Be(completedAt);
    }

    [Fact]
    public void PaymentResponseDTO_WithNullOptionalFields_ShouldBeValid()
    {
        var id = Guid.NewGuid();
        var budgetId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var clientId = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var dto = new PaymentResponseDTO(
            id, "PAY-001", budgetId, "BUD-001", orderId, "ORD-001", clientId, "Carlos Silva",
            500.00m, "Pending", "CreditCard", null, null, null,
            createdAt, null, null);

        dto.ExternalId.Should().BeNull();
        dto.ExternalUrl.Should().BeNull();
        dto.FailureReason.Should().BeNull();
        dto.ProcessedAt.Should().BeNull();
        dto.CompletedAt.Should().BeNull();
    }

    [Fact]
    public void PaymentListItemDTO_ShouldBeCreatedCorrectly()
    {
        var id = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var completedAt = DateTime.UtcNow.AddMinutes(5);
        var dto = new PaymentListItemDTO(id, "PAY-001", "ORD-001", "Carlos Silva", 500.00m, "Completed", "CreditCard", createdAt, completedAt);

        dto.Id.Should().Be(id);
        dto.Code.Should().Be("PAY-001");
        dto.OrderCode.Should().Be("ORD-001");
        dto.ClientName.Should().Be("Carlos Silva");
        dto.Amount.Should().Be(500.00m);
        dto.Status.Should().Be("Completed");
        dto.Method.Should().Be("CreditCard");
        dto.CreatedAt.Should().Be(createdAt);
        dto.CompletedAt.Should().Be(completedAt);
    }

    [Fact]
    public void PaymentListItemDTO_WithNullCompletedAt_ShouldBeValid()
    {
        var id = Guid.NewGuid();
        var createdAt = DateTime.UtcNow;
        var dto = new PaymentListItemDTO(id, "PAY-001", "ORD-001", "Carlos Silva", 500.00m, "Pending", "CreditCard", createdAt, null);

        dto.CompletedAt.Should().BeNull();
    }

    [Fact]
    public void PaymentListResponseDTO_ShouldContainItems()
    {
        var createdAt = DateTime.UtcNow;
        var items = new List<PaymentListItemDTO>
        {
            new(Guid.NewGuid(), "PAY-001", "ORD-001", "Carlos Silva", 500.00m, "Completed", "CreditCard", createdAt, createdAt.AddMinutes(5)),
            new(Guid.NewGuid(), "PAY-002", "ORD-002", "Maria Santos", 750.00m, "Pending", "Pix", createdAt, null)
        };
        var dto = new PaymentListResponseDTO(items, 1, 10, 2, 1);

        dto.Items.Should().HaveCount(2);
        dto.TotalCount.Should().Be(2);
        dto.Page.Should().Be(1);
        dto.PageSize.Should().Be(10);
        dto.TotalPages.Should().Be(1);
    }

    [Fact]
    public void WebhookPayloadDTO_ShouldBeCreatedCorrectly()
    {
        var data = new WebhookDataDTO("12345", "approved");
        var dto = new WebhookPayloadDTO("payment.updated", "payment", data);

        dto.Action.Should().Be("payment.updated");
        dto.Type.Should().Be("payment");
        dto.Data.Should().Be(data);
        dto.Data.Id.Should().Be("12345");
        dto.Data.Status.Should().Be("approved");
    }

    [Fact]
    public void WebhookDataDTO_WithNullStatus_ShouldBeValid()
    {
        var dto = new WebhookDataDTO("12345", null);

        dto.Id.Should().Be("12345");
        dto.Status.Should().BeNull();
    }
}
