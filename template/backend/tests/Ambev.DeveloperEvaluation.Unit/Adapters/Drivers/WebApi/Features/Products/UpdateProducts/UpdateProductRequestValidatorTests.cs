using Ambev.DeveloperEvaluation.WebApi.Features.Products.UpdateProducts;
using FluentValidation.TestHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Products.UpdateProducts
{
    public class UpdateProductRequestValidatorTests
    {
        private readonly UpdateProductRequestValidator _validator;

        public UpdateProductRequestValidatorTests()
        {
            _validator = new UpdateProductRequestValidator();
        }

        [Fact]
        public void Should_Have_Error_When_Title_Is_Empty()
        {
            var request = new UpdateProductRequest
            {
                Title = "",
                Description = "Valid Description",
                Price = 10m
            };

            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Title);
        }

        [Fact]
        public void Should_Have_Error_When_Description_Is_Empty()
        {
            var request = new UpdateProductRequest
            {
                Title = "Valid Title",
                Description = "",
                Price = 10m
            };

            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Description);
        }

        [Fact]
        public void Should_Have_Error_When_Price_Is_Negative()
        {
            var request = new UpdateProductRequest
            {
                Title = "Valid Title",
                Description = "Valid Description",
                Price = -1m
            };

            var result = _validator.TestValidate(request);
            result.ShouldHaveValidationErrorFor(r => r.Price);
        }

        [Fact]
        public void Should_Not_Have_Error_For_Valid_Request()
        {
            var request = new UpdateProductRequest
            {
                Title = "Valid Title",
                Description = "Valid Description",
                Price = 100m
            };

            var result = _validator.TestValidate(request);
            result.ShouldNotHaveValidationErrorFor(r => r.Title);
            result.ShouldNotHaveValidationErrorFor(r => r.Description);
            result.ShouldNotHaveValidationErrorFor(r => r.Price);
        }
    }
}