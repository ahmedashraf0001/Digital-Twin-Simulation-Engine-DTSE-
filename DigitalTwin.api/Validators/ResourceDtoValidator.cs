using DigitalTwin.Core.DTOs;
using FluentValidation;

namespace DigitalTwin.Web.Validators
{
    public class ResourceDtoValidator : AbstractValidator<ResourceDto>
    {
        private static readonly string[] ValidTypes = { "Human", "Equipment", "Material" };
        private static readonly string[] ValidStatuses = { "InUse", "Released" };

        public ResourceDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Resource name is required")
                .MinimumLength(2)
                .WithMessage("Resource name must be at least 2 characters")
                .MaximumLength(100)
                .WithMessage("Resource name must not exceed 100 characters");

            RuleFor(x => x.Type)
                .Must(type => ValidTypes.Contains(type))
                .WithMessage($"Type must be one of: {string.Join(", ", ValidTypes)}");

            RuleFor(x => x.Status)
                .Must(status => ValidStatuses.Contains(status))
                .WithMessage($"Status must be one of: {string.Join(", ", ValidStatuses)}");

            RuleFor(x => x.HourlyRate)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Hourly rate cannot be negative");

            RuleFor(x => x.IdleRate)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Idle rate cannot be negative");

            RuleFor(x => x.Capacity)
                .GreaterThan(0)
                .WithMessage("Capacity must be greater than zero");

            RuleFor(x => x.Available)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Available cannot be negative")
                .LessThanOrEqualTo(x => x.Capacity)
                .WithMessage("Available cannot exceed capacity");
        }
    }
}
