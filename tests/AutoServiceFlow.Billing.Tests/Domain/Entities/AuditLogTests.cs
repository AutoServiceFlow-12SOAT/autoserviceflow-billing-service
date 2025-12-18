using AutoServiceFlow.Billing.Domain.Entities.AuditEntities;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class AuditLogTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateAuditLog()
    {
        var auditLog = AuditLog.Create("Budget", "123", "CREATE");

        auditLog.Should().NotBeNull();
        auditLog.Id.Should().NotBeEmpty();
        auditLog.EntityType.Should().Be("Budget");
        auditLog.EntityId.Should().Be("123");
        auditLog.Action.Should().Be("CREATE");
        auditLog.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Create_WithAllOptionalParameters_ShouldSetAllFields()
    {
        var auditLog = AuditLog.Create(
            "Payment", "456", "UPDATE",
            userId: "user-1",
            userName: "Carlos Silva",
            ipAddress: "192.168.1.1",
            userAgent: "Mozilla/5.0",
            oldValues: "{\"status\":\"pending\"}",
            newValues: "{\"status\":\"approved\"}",
            amount: 150.50m,
            additionalInfo: "Extra info"
        );

        auditLog.UserId.Should().Be("user-1");
        auditLog.UserName.Should().Be("Carlos Silva");
        auditLog.IpAddress.Should().Be("192.168.1.1");
        auditLog.UserAgent.Should().Be("Mozilla/5.0");
        auditLog.OldValues.Should().Be("{\"status\":\"pending\"}");
        auditLog.NewValues.Should().Be("{\"status\":\"approved\"}");
        auditLog.Amount.Should().Be(150.50m);
        auditLog.AdditionalInfo.Should().Be("Extra info");
    }

    [Fact]
    public void Create_WithEmptyEntityType_ShouldThrowException()
    {
        var act = () => AuditLog.Create("", "123", "CREATE");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Tipo de entidade*vazio*");
    }

    [Fact]
    public void Create_WithEmptyEntityId_ShouldThrowException()
    {
        var act = () => AuditLog.Create("Budget", "", "CREATE");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*ID da entidade*vazio*");
    }

    [Fact]
    public void Create_WithEmptyAction_ShouldThrowException()
    {
        var act = () => AuditLog.Create("Budget", "123", "");

        act.Should().Throw<ArgumentException>()
            .WithMessage("*Ação*vazia*");
    }

    [Fact]
    public void Create_WithWhitespaceEntityType_ShouldThrowException()
    {
        var act = () => AuditLog.Create("   ", "123", "CREATE");

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AuditActions_ShouldHaveCorrectValues()
    {
        AuditActions.BudgetCreated.Should().Be("BUDGET_CREATED");
        AuditActions.BudgetApproved.Should().Be("BUDGET_APPROVED");
        AuditActions.BudgetRejected.Should().Be("BUDGET_REJECTED");
        AuditActions.BudgetItemAdded.Should().Be("BUDGET_ITEM_ADDED");
        AuditActions.PaymentCreated.Should().Be("PAYMENT_CREATED");
        AuditActions.PaymentApproved.Should().Be("PAYMENT_APPROVED");
        AuditActions.PaymentRejected.Should().Be("PAYMENT_REJECTED");
        AuditActions.PaymentRefunded.Should().Be("PAYMENT_REFUNDED");
        AuditActions.WebhookReceived.Should().Be("WEBHOOK_RECEIVED");
        AuditActions.WebhookProcessed.Should().Be("WEBHOOK_PROCESSED");
    }
}
