using FluentValidation;
using TaskProject.DTOs;

namespace TaskProject.Validators
{
    public class TaskQueryParamsValidator: AbstractValidator<TaskQueryParams>
    {
        public TaskQueryParamsValidator()
        {
            RuleFor(x => x.Page)
            .NotEmpty().WithMessage("Номер страницы обязателен")
            .GreaterThan(0).WithMessage("Page должен быть больше 0");

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 100).WithMessage("PageSize должен быть от 1 до 100");
        }
    }
}
