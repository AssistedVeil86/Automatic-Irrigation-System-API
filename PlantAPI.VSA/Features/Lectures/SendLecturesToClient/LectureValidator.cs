using FluentValidation;

namespace PlantAPI.VSA.Features.Lectures.SendLecturesToClient;

public class LectureValidator : AbstractValidator<LectureRequest>
{
    public LectureValidator()
    {
        RuleFor(x => x.MoistureValue)
            .InclusiveBetween(0, 100)
            .WithMessage("Moisture must be between 0 and 100%");
        
        RuleFor(x => x.TemperatureValue)
            .InclusiveBetween(-40, 80)
            .WithMessage("Temperature must be between -40°C and 80°C");
    }
}