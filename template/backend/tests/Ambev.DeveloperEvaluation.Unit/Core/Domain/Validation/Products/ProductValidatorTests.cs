using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Validation.Products;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Core.Domain.Validation.Products
{
    public class ProductValidatorTests
    {
        private readonly ProductValidator _validator;

        public ProductValidatorTests()
        {
            _validator = new ProductValidator();
        }

        [Fact]
        public void Should_Pass_When_Valid_Product()
        {
            var product = new Product
            {
                Title = "Valid Product",
                Description = "This is a valid product description.",
                Price = 100
            };

            var result = _validator.TestValidate(product);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Fail_When_Title_Is_Empty()
        {
            var product = new Product { Title = "" };
            var result = _validator.TestValidate(product);

            result.ShouldHaveValidationErrorFor(p => p.Title);
        }

        [Fact]
        public void Should_Fail_When_Title_Too_Short()
        {
            var product = new Product { Title = "ab" };
            var result = _validator.TestValidate(product);

            result.ShouldHaveValidationErrorFor(p => p.Title);
        }

        [Fact]
        public void Should_Fail_When_Description_Is_Empty()
        {
            var product = new Product { Description = "" };
            var result = _validator.TestValidate(product);

            result.ShouldHaveValidationErrorFor(p => p.Description);
        }

        [Fact]
        public void Should_Fail_When_Description_Too_Short()
        {
            var product = new Product { Description = "abcd" };
            var result = _validator.TestValidate(product);

            result.ShouldHaveValidationErrorFor(p => p.Description);
        }

        [Fact]
        public void Should_Fail_When_Price_Is_Negative()
        {
            var product = new Product { Price = -10 };
            var result = _validator.TestValidate(product);

            result.ShouldHaveValidationErrorFor(p => p.Price);
        }
    }
}