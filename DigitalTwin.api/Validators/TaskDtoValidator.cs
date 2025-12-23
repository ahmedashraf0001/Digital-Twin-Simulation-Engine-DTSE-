using DigitalTwin.Core.DTOs;
using FluentValidation;

namespace DigitalTwin.Web.Validators
{
    public class TaskDtoValidator : AbstractValidator<TaskDto>
    {
        private static readonly string[] ValidStatuses = { "Pending", "Ready", "Running", "Complete" };

        public TaskDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Task name is required")
                .MinimumLength(3)
                .WithMessage("Task name must be at least 3 characters")
                .MaximumLength(100)
                .WithMessage("Task name must not exceed 100 characters");

            RuleFor(x => x.Duration)
                .GreaterThan(0)
                .WithMessage("Task duration must be greater than zero");

            RuleFor(x => x.ReadyAt)
                .GreaterThanOrEqualTo(0)
                .WithMessage("ReadyAt cannot be negative");

            RuleFor(x => x.SetupCost)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Setup cost cannot be negative");

            RuleFor(x => x.Status)
                .Must(status => ValidStatuses.Contains(status))
                .WithMessage($"Status must be one of: {string.Join(", ", ValidStatuses)}");

            RuleFor(x => x.RequiredResources)
                .NotNull()
                .WithMessage("Required resources cannot be null");

            RuleForEach(x => x.RequiredResources)
                .SetValidator(new ResourceRequirementDtoValidator());

            RuleFor(x => x.Dependencies)
                .NotNull()
                .WithMessage("Dependencies cannot be null");

            RuleFor(x => x.Dependencies)
                .Must(d => d.Distinct().Count() == d.Count)
                .WithMessage("Duplicate dependencies are not allowed");

            RuleFor(x => x)
                .Must(NoSelfDependency)
                .WithMessage("Task cannot depend on itself");
        }

        private bool NoSelfDependency(TaskDto task)
        {
            if (task.Id == null) return true;
            return !task.Dependencies.Contains(task.Id.Value);
        }
    }
}
