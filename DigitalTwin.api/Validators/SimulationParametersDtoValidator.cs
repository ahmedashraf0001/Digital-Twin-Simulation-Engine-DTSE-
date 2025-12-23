using DigitalTwin.Core.DTOs;
using FastEndpoints;
using FluentValidation;

namespace DigitalTwin.Web.Validators
{
    public class SimulationParametersDtoValidator : Validator<SimulationParametersDto>
    {
        public SimulationParametersDtoValidator()
        {
            RuleFor(x => x.SimulationName)
                .NotEmpty()
                .WithMessage("Simulation name is required")
                .MinimumLength(3)
                .WithMessage("Simulation name must be at least 3 characters")
                .MaximumLength(200)
                .WithMessage("Simulation name must not exceed 200 characters");

            RuleFor(x => x.Tasks)
                .NotNull()
                .WithMessage("Tasks list cannot be null")
                .NotEmpty()
                .WithMessage("At least one task is required");

            RuleForEach(x => x.Tasks)
                .SetValidator(new TaskDtoValidator());

            RuleFor(x => x.Resources)
                .NotNull()
                .WithMessage("Resources list cannot be null")
                .NotEmpty()
                .WithMessage("At least one resource is required");

            RuleForEach(x => x.Resources)
                .SetValidator(new ResourceDtoValidator());

            // Validate that all resource requirements reference existing resources
            RuleFor(x => x)
                .Must(ValidateResourceReferences)
                .WithMessage("One or more tasks reference resources that do not exist in the resources list");

            // Validate that all task dependencies reference existing tasks
            RuleFor(x => x)
                .Must(ValidateTaskDependencies)
                .WithMessage("One or more tasks reference dependencies that do not exist in the tasks list");
        }

        private bool ValidateResourceReferences(SimulationParametersDto dto)
        {
            var resourceIds = dto.Resources
                .Where(r => r.Id.HasValue)
                .Select(r => r.Id!.Value)
                .ToHashSet();

            foreach (var task in dto.Tasks)
            {
                foreach (var requirement in task.RequiredResources)
                {
                    if (!resourceIds.Contains(requirement.ResourceId))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private bool ValidateTaskDependencies(SimulationParametersDto dto)
        {
            var taskIds = dto.Tasks
                .Where(t => t.Id.HasValue)
                .Select(t => t.Id!.Value)
                .ToHashSet();

            foreach (var task in dto.Tasks)
            {
                foreach (var dependency in task.Dependencies)
                {
                    if (!taskIds.Contains(dependency))
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
