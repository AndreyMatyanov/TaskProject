using System;
using System.Collections.Generic;
using System.Text;
using TaskProject.DTOs;
using TaskProject.Validators;
using FluentValidation.TestHelper;

namespace TaskProject.Tests.Validators
{
    public class TaskQueryParamsValidatorTests
    {
        [Fact]
        public async Task SetQueryParamsPageZero_ShouldHaveValidationError()
        {
            var validator = new TaskQueryParamsValidator();
            var result = validator.TestValidate(new TaskQueryParams { Page = 0 });
            result.ShouldHaveValidationErrorFor(x => x.Page);
        }

        [Fact]
        public async Task SetQueryParamsPageSizeZero_ShouldHaveValidationError()
        {
            var validator = new TaskQueryParamsValidator();
            var result = validator.TestValidate(new TaskQueryParams { PageSize = 0 });
            result.ShouldHaveValidationErrorFor(x => x.PageSize);
        }

        [Fact]
        public async Task SetQueryParamsPageSizeGreatThanMax_ShouldHaveValidationError()
        {
            var validator = new TaskQueryParamsValidator();
            var result = validator.TestValidate(new TaskQueryParams { PageSize = 101 });
            result.ShouldHaveValidationErrorFor(x => x.PageSize);
        }

        [Fact]
        public async Task SetQueryParamsDefault_ShouldNotHaveAnyValidationErrors()
        {
            var validator = new TaskQueryParamsValidator();
            var result = validator.TestValidate(new TaskQueryParams());
            result.ShouldNotHaveAnyValidationErrors();
        }
    }
}
