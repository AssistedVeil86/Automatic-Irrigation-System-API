using FluentValidation;
using PlantAPI.VSA.Shared.DTOs;

namespace PlantAPI.VSA.Shared.Validators;

public class PlantRequestValidator : AbstractValidator<PlantRequest>
{
    public PlantRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Plant Name is Required")
            .Length(4, 100).WithMessage("Plant Name should be between 5 and 100 characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Plant Description is Required")
            .Length(15, 300).WithMessage("Plant Description should be between 15 and 300 characters");
    }
}