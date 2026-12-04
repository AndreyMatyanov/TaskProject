using TaskProject.DTOs;
using TaskProject.Validators;
using FluentValidation.TestHelper;

namespace TaskProject.Tests.Validators
{
    public class TaskQueryParamsValidatorTests
    {
        private readonly TaskQueryParamsValidator _validator = new();

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void Validate_InvalidPage_ShouldHaveError(int page)
        {
            var result = _validator.TestValidate(new TaskQueryParams { Page = page });
            result.ShouldHaveValidationErrorFor(x => x.Page);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(101)]
        public void Validate_InvalidPageSize_ShouldHaveError(int pageSize)
        {
            var result = _validator.TestValidate(new TaskQueryParams { PageSize = pageSize });
            result.ShouldHaveValidationErrorFor(x => x.PageSize);
        }

        [Fact]
        public void Validate_TaskQueryParamsDefault_ShouldNotHaveError()
        {
            var result = _validator.TestValidate(new TaskQueryParams());
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
