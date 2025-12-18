using AutoServiceFlow.Billing.Application.Contracts.DTOs.BudgetDTOs;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.Create;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Validators;
using FluentValidation.TestHelper;

namespace AutoServiceFlow.Billing.Tests.Application.Validators;

public class CreateBudgetValidatorTests
{
    private readonly CreateBudgetValidator _validator = new();

    private CreateBudgetCommand CreateValidCommand()
    {
        var request = new BudgetRequestDTO(
            Guid.NewGuid(),
            "ORD-001",
            Guid.NewGuid(),
            "Carlos Silva",
            "carlos@email.com",
            Guid.NewGuid(),
            "Honda Civic 2023"
        );
        return new CreateBudgetCommand(request);
    }

    [Fact]
    public void Validate_WithValidData_ShouldNotHaveErrors()
    {
        var command = CreateValidCommand();

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyOrderId_ShouldHaveError()
    {
        var request = new BudgetRequestDTO(
            Guid.Empty,
            "ORD-001",
            Guid.NewGuid(),
            "Carlos Silva",
            "carlos@email.com",
            Guid.NewGuid(),
            "Honda Civic 2023"
        );
        var command = new CreateBudgetCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.OrderId)
            .WithErrorMessage("ID da ordem é obrigatório.");
    }

    [Fact]
    public void Validate_WithEmptyOrderCode_ShouldHaveError()
    {
        var request = new BudgetRequestDTO(
            Guid.NewGuid(),
            "",
            Guid.NewGuid(),
            "Carlos Silva",
            "carlos@email.com",
            Guid.NewGuid(),
            "Honda Civic 2023"
        );
        var command = new CreateBudgetCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.OrderCode)
            .WithErrorMessage("Código da ordem é obrigatório.");
    }

    [Fact]
    public void Validate_WithOrderCodeTooLong_ShouldHaveError()
    {
        var request = new BudgetRequestDTO(
            Guid.NewGuid(),
            new string('A', 51),
            Guid.NewGuid(),
            "Carlos Silva",
            "carlos@email.com",
            Guid.NewGuid(),
            "Honda Civic 2023"
        );
        var command = new CreateBudgetCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.OrderCode)
            .WithErrorMessage("Código da ordem não pode exceder 50 caracteres.");
    }

    [Fact]
    public void Validate_WithEmptyClientId_ShouldHaveError()
    {
        var request = new BudgetRequestDTO(
            Guid.NewGuid(),
            "ORD-001",
            Guid.Empty,
            "Carlos Silva",
            "carlos@email.com",
            Guid.NewGuid(),
            "Honda Civic 2023"
        );
        var command = new CreateBudgetCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.ClientId)
            .WithErrorMessage("ID do cliente é obrigatório.");
    }

    [Fact]
    public void Validate_WithEmptyClientName_ShouldHaveError()
    {
        var request = new BudgetRequestDTO(
            Guid.NewGuid(),
            "ORD-001",
            Guid.NewGuid(),
            "",
            "carlos@email.com",
            Guid.NewGuid(),
            "Honda Civic 2023"
        );
        var command = new CreateBudgetCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.ClientName)
            .WithErrorMessage("Nome do cliente é obrigatório.");
    }

    [Fact]
    public void Validate_WithClientNameTooLong_ShouldHaveError()
    {
        var request = new BudgetRequestDTO(
            Guid.NewGuid(),
            "ORD-001",
            Guid.NewGuid(),
            new string('A', 201),
            "carlos@email.com",
            Guid.NewGuid(),
            "Honda Civic 2023"
        );
        var command = new CreateBudgetCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.ClientName)
            .WithErrorMessage("Nome do cliente não pode exceder 200 caracteres.");
    }

    [Fact]
    public void Validate_WithEmptyClientEmail_ShouldHaveError()
    {
        var request = new BudgetRequestDTO(
            Guid.NewGuid(),
            "ORD-001",
            Guid.NewGuid(),
            "Carlos Silva",
            "",
            Guid.NewGuid(),
            "Honda Civic 2023"
        );
        var command = new CreateBudgetCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.ClientEmail)
            .WithErrorMessage("Email do cliente é obrigatório.");
    }

    [Fact]
    public void Validate_WithInvalidClientEmail_ShouldHaveError()
    {
        var request = new BudgetRequestDTO(
            Guid.NewGuid(),
            "ORD-001",
            Guid.NewGuid(),
            "Carlos Silva",
            "invalid-email",
            Guid.NewGuid(),
            "Honda Civic 2023"
        );
        var command = new CreateBudgetCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.ClientEmail)
            .WithErrorMessage("Email do cliente inválido.");
    }

    [Fact]
    public void Validate_WithEmptyVehicleId_ShouldHaveError()
    {
        var request = new BudgetRequestDTO(
            Guid.NewGuid(),
            "ORD-001",
            Guid.NewGuid(),
            "Carlos Silva",
            "carlos@email.com",
            Guid.Empty,
            "Honda Civic 2023"
        );
        var command = new CreateBudgetCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.VehicleId)
            .WithErrorMessage("ID do veículo é obrigatório.");
    }

    [Fact]
    public void Validate_WithEmptyVehicleDescription_ShouldHaveError()
    {
        var request = new BudgetRequestDTO(
            Guid.NewGuid(),
            "ORD-001",
            Guid.NewGuid(),
            "Carlos Silva",
            "carlos@email.com",
            Guid.NewGuid(),
            ""
        );
        var command = new CreateBudgetCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.VehicleDescription)
            .WithErrorMessage("Descrição do veículo é obrigatória.");
    }

    [Fact]
    public void Validate_WithVehicleDescriptionTooLong_ShouldHaveError()
    {
        var request = new BudgetRequestDTO(
            Guid.NewGuid(),
            "ORD-001",
            Guid.NewGuid(),
            "Carlos Silva",
            "carlos@email.com",
            Guid.NewGuid(),
            new string('A', 201)
        );
        var command = new CreateBudgetCommand(request);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Request.VehicleDescription)
            .WithErrorMessage("Descrição do veículo não pode exceder 200 caracteres.");
    }
}
