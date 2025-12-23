using DigitalTwin.Core.DTOs;
using FastEndpoints;
using FluentValidation;

namespace DigitalTwin.Web.Validators
{
    public class CompareRunsRequestDtoValidator : Validator<CompareRunsRequestDto>
    {
        public CompareRunsRequestDtoValidator()
        {
            RuleFor(x => x.FirstRunId)
                .NotEmpty()
                .WithMessage("First run ID is required");

            RuleFor(x => x.SecondRunId)
                .NotEmpty()
                .WithMessage("Second run ID is required");

            RuleFor(x => x)
                .Must(x => x.FirstRunId != x.SecondRunId)
                .WithMessage("Cannot compare a simulation run with itself");
        }
    }
}
