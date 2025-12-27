using AutoServiceFlow.Billing.Application.Contracts.Dtos.BudgetDtos;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Commands.AddItem;
using AutoServiceFlow.Billing.Application.UseCases.Budgets.Validators;
using FluentValidation.TestHelper;

namespace AutoServiceFlow.Billing.Tests.Application.Validators;

public class AddBudgetItemValidatorTests
{
    private readonly AddBudgetItemValidator _validator = new();

    [Fact]
    public void Validate_WithValidData_ShouldNotHaveErrors()
    {
        var item = new AddBudgetItemDto("Service", "Oil Change", "Complete oil change", 1, 150.00m);
        var command = new AddBudgetItemCommand(Guid.NewGuid(), item);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyBudgetId_ShouldHaveError()
    {
        var item = new AddBudgetItemDto("Service", "Oil Change", "Complete oil change", 1, 150.00m);
        var command = new AddBudgetItemCommand(Guid.Empty, item);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.BudgetId)
            .WithErrorMessage("ID do orçamento é obrigatório.");
    }

    [Fact]
    public void Validate_WithEmptyType_ShouldHaveError()
    {
        var item = new AddBudgetItemDto("", "Oil Change", "Complete oil change", 1, 150.00m);
        var command = new AddBudgetItemCommand(Guid.NewGuid(), item);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Item.Type)
            .WithErrorMessage("Tipo do item é obrigatório.");
    }

    [Theory]
    [InlineData("Invalid")]
    [InlineData("Product")]
    [InlineData("Labor")]
    public void Validate_WithInvalidType_ShouldHaveError(string type)
    {
        var item = new AddBudgetItemDto(type, "Oil Change", "Complete oil change", 1, 150.00m);
        var command = new AddBudgetItemCommand(Guid.NewGuid(), item);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Item.Type)
            .WithErrorMessage("Tipo do item deve ser 'Service' ou 'Part'.");
    }

    [Theory]
    [InlineData("Service")]
    [InlineData("service")]
    [InlineData("Part")]
    [InlineData("part")]
    public void Validate_WithValidType_ShouldNotHaveError(string type)
    {
        var item = new AddBudgetItemDto(type, "Oil Change", "Complete oil change", 1, 150.00m);
        var command = new AddBudgetItemCommand(Guid.NewGuid(), item);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Item.Type);
    }

    [Fact]
    public void Validate_WithEmptyName_ShouldHaveError()
    {
        var item = new AddBudgetItemDto("Service", "", "Complete oil change", 1, 150.00m);
        var command = new AddBudgetItemCommand(Guid.NewGuid(), item);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Item.Name)
            .WithErrorMessage("Nome do item é obrigatório.");
    }

    [Fact]
    public void Validate_WithNameTooLong_ShouldHaveError()
    {
        var item = new AddBudgetItemDto("Service", new string('A', 201), "Complete oil change", 1, 150.00m);
        var command = new AddBudgetItemCommand(Guid.NewGuid(), item);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Item.Name)
            .WithErrorMessage("Nome do item não pode exceder 200 caracteres.");
    }

    [Fact]
    public void Validate_WithZeroQuantity_ShouldHaveError()
    {
        var item = new AddBudgetItemDto("Service", "Oil Change", "Complete oil change", 0, 150.00m);
        var command = new AddBudgetItemCommand(Guid.NewGuid(), item);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Item.Quantity)
            .WithErrorMessage("Quantidade deve ser maior que zero.");
    }

    [Fact]
    public void Validate_WithNegativeQuantity_ShouldHaveError()
    {
        var item = new AddBudgetItemDto("Service", "Oil Change", "Complete oil change", -1, 150.00m);
        var command = new AddBudgetItemCommand(Guid.NewGuid(), item);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Item.Quantity)
            .WithErrorMessage("Quantidade deve ser maior que zero.");
    }

    [Fact]
    public void Validate_WithNegativeUnitPrice_ShouldHaveError()
    {
        var item = new AddBudgetItemDto("Service", "Oil Change", "Complete oil change", 1, -10.00m);
        var command = new AddBudgetItemCommand(Guid.NewGuid(), item);

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(x => x.Item.UnitPrice)
            .WithErrorMessage("Preço unitário não pode ser negativo.");
    }

    [Fact]
    public void Validate_WithZeroUnitPrice_ShouldNotHaveError()
    {
        var item = new AddBudgetItemDto("Service", "Oil Change", "Complete oil change", 1, 0m);
        var command = new AddBudgetItemCommand(Guid.NewGuid(), item);

        var result = _validator.TestValidate(command);

        result.ShouldNotHaveValidationErrorFor(x => x.Item.UnitPrice);
    }
}
