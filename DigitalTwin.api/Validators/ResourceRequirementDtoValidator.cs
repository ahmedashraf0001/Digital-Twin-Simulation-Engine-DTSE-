using DigitalTwin.Core.DTOs;
using FluentValidation;

namespace DigitalTwin.Web.Validators
{
    public class ResourceRequirementDtoValidator : AbstractValidator<ResourceRequirementDto>
    {
        public ResourceRequirementDtoValidator()
        {
            RuleFor(x => x.ResourceId)
                .NotEmpty()
                .WithMessage("Resource ID is required");

            RuleFor(x => x.RequiredQuantity)
                .GreaterThan(0)
                .WithMessage("Required quantity must be greater than zero");
        }
    }
}
