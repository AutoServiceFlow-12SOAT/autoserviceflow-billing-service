using AutoServiceFlow.Billing.Domain.Entities.AuditEntities;
using FluentAssertions;

namespace AutoServiceFlow.Billing.Tests.Domain.Entities;

public class AuditLogCompleteTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreateLog()
    {
        var entityId = Guid.NewGuid().ToString();
        var log = AuditLog.Create("Budget", entityId, "Created");

        log.Should().NotBeNull();
        log.EntityType.Should().Be("Budget");
        log.EntityId.Should().Be(entityId);
        log.Action.Should().Be("Created");
    }

    [Fact]
    public void Create_ShouldGenerateUniqueId()
    {
        var log1 = AuditLog.Create("Budget", Guid.NewGuid().ToString(), "Created");
        var log2 = AuditLog.Create("Budget", Guid.NewGuid().ToString(), "Created");

        log1.Id.Should().NotBe(log2.Id);
        log1.Id.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void Create_ShouldSetCreatedAtToNow()
    {
        var before = DateTime.UtcNow;
        var log = AuditLog.Create("Budget", Guid.NewGuid().ToString(), "Created");
        var after = DateTime.UtcNow;

        log.CreatedAt.Should().BeOnOrAfter(before);
        log.CreatedAt.Should().BeOnOrBefore(after);
    }

    [Fact]
    public void Create_WithNullOptionalParams_ShouldAllowNull()
    {
        var log = AuditLog.Create("Payment", Guid.NewGuid().ToString(), "Updated");

        log.UserId.Should().BeNull();
        log.UserName.Should().BeNull();
        log.IpAddress.Should().BeNull();
    }

    [Fact]
    public void Create_WithDifferentEntityTypes_ShouldWork()
    {
        var entityTypes = new[] { "Budget", "Payment", "BudgetItem", "Invoice" };

        foreach (var entityType in entityTypes)
        {
            var log = AuditLog.Create(entityType, Guid.NewGuid().ToString(), "Created");
            log.EntityType.Should().Be(entityType);
        }
    }

    [Fact]
    public void Create_WithDifferentActions_ShouldWork()
    {
        var actions = new[] { "Created", "Updated", "Deleted", "Approved", "Rejected" };

        foreach (var action in actions)
        {
            var log = AuditLog.Create("Budget", Guid.NewGuid().ToString(), action);
            log.Action.Should().Be(action);
        }
    }

    [Fact]
    public void Create_WithAllOptionalParams_ShouldSetAllValues()
    {
        var log = AuditLog.Create(
            "Budget",
            Guid.NewGuid().ToString(),
            "Updated",
            userId: "user-123",
            userName: "Carlos Silva",
            ipAddress: "192.168.1.1",
            userAgent: "Mozilla/5.0",
            oldValues: "{\"status\":\"Pending\"}",
            newValues: "{\"status\":\"Approved\"}",
            amount: 1500m,
            additionalInfo: "Approved by manager"
        );

        log.UserId.Should().Be("user-123");
        log.UserName.Should().Be("Carlos Silva");
        log.IpAddress.Should().Be("192.168.1.1");
        log.UserAgent.Should().Be("Mozilla/5.0");
        log.OldValues.Should().Be("{\"status\":\"Pending\"}");
        log.NewValues.Should().Be("{\"status\":\"Approved\"}");
        log.Amount.Should().Be(1500m);
        log.AdditionalInfo.Should().Be("Approved by manager");
    }

    [Fact]
    public void Create_WithEmptyEntityType_ShouldThrow()
    {
        var act = () => AuditLog.Create("", Guid.NewGuid().ToString(), "Created");
        act.Should().Throw<ArgumentException>().WithMessage("*Tipo de entidade*vazio*");
    }

    [Fact]
    public void Create_WithWhitespaceEntityType_ShouldThrow()
    {
        var act = () => AuditLog.Create("   ", Guid.NewGuid().ToString(), "Created");
        act.Should().Throw<ArgumentException>().WithMessage("*Tipo de entidade*vazio*");
    }

    [Fact]
    public void Create_WithEmptyEntityId_ShouldThrow()
    {
        var act = () => AuditLog.Create("Budget", "", "Created");
        act.Should().Throw<ArgumentException>().WithMessage("*ID da entidade*vazio*");
    }

    [Fact]
    public void Create_WithWhitespaceEntityId_ShouldThrow()
    {
        var act = () => AuditLog.Create("Budget", "   ", "Created");
        act.Should().Throw<ArgumentException>().WithMessage("*ID da entidade*vazio*");
    }

    [Fact]
    public void Create_WithEmptyAction_ShouldThrow()
    {
        var act = () => AuditLog.Create("Budget", Guid.NewGuid().ToString(), "");
        act.Should().Throw<ArgumentException>().WithMessage("*Ação*vazia*");
    }

    [Fact]
    public void Create_WithWhitespaceAction_ShouldThrow()
    {
        var act = () => AuditLog.Create("Budget", Guid.NewGuid().ToString(), "   ");
        act.Should().Throw<ArgumentException>().WithMessage("*Ação*vazia*");
    }

    [Fact]
    public void Create_SameEntityId_DifferentLogs_ShouldHaveDifferentLogIds()
    {
        var entityId = Guid.NewGuid().ToString();
        var log1 = AuditLog.Create("Budget", entityId, "Created");
        var log2 = AuditLog.Create("Budget", entityId, "Updated");

        log1.Id.Should().NotBe(log2.Id);
        log1.EntityId.Should().Be(log2.EntityId);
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
