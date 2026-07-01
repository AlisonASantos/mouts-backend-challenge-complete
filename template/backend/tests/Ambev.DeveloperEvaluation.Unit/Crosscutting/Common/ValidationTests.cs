using Ambev.DeveloperEvaluation.Common.Validation;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using NSubstitute;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Crosscutting.Common
{
    public class ValidationTests
    {
        [Fact]
        public void ValidationErrorDetail_Should_Set_Properties()
        {
            var detail = new ValidationErrorDetail
            {
                Error = "ERR001",
                Detail = "Field is required"
            };

            detail.Error.Should().Be("ERR001");
            detail.Detail.Should().Be("Field is required");
        }

        [Fact]
        public void ValidationErrorDetail_Should_Convert_From_ValidationFailure()
        {
            var failure = new ValidationFailure("Field", "Field is required")
            {
                ErrorCode = "NotEmpty"
            };

            var detail = (ValidationErrorDetail)failure;

            detail.Error.Should().Be("NotEmpty");
            detail.Detail.Should().Be("Field is required");
        }

        [Fact]
        public void ValidationResultDetail_Should_Set_Properties()
        {
            var result = new ValidationResultDetail
            {
                IsValid = false,
                Errors = new List<ValidationErrorDetail>
                {
                    new() { Error = "ERR", Detail = "Error" }
                }
            };

            result.IsValid.Should().BeFalse();
            result.Errors.Should().HaveCount(1);
        }

        [Fact]
        public void ValidationResultDetail_Should_Create_From_ValidationResult()
        {
            var failures = new List<ValidationFailure>
            {
                new("Field1", "Required") { ErrorCode = "NotEmpty" },
                new("Field2", "Too short") { ErrorCode = "MinLength" }
            };
            var validationResult = new FluentValidation.Results.ValidationResult(failures);

            var detail = new ValidationResultDetail(validationResult);

            detail.IsValid.Should().BeFalse();
            detail.Errors.Should().HaveCount(2);
        }

        [Fact]
        public void ValidationResultDetail_Should_Create_From_Valid_Result()
        {
            var validationResult = new FluentValidation.Results.ValidationResult();

            var detail = new ValidationResultDetail(validationResult);

            detail.IsValid.Should().BeTrue();
            detail.Errors.Should().BeEmpty();
        }

        [Fact]
        public async Task ValidationBehavior_Should_CallNext_When_NoValidators()
        {
            var validators = Enumerable.Empty<IValidator<TestRequest>>();
            var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
            var request = new TestRequest();
            var expectedResponse = new TestResponse { Value = "ok" };

            var result = await behavior.Handle(request, () => Task.FromResult(expectedResponse), CancellationToken.None);

            result.Value.Should().Be("ok");
        }

        [Fact]
        public async Task ValidationBehavior_Should_CallNext_When_ValidationPasses()
        {
            var validator = Substitute.For<IValidator<TestRequest>>();
            validator.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>())
                .Returns(new ValidationResult());

            var validators = new List<IValidator<TestRequest>> { validator };
            var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
            var request = new TestRequest();
            var expectedResponse = new TestResponse { Value = "ok" };

            var result = await behavior.Handle(request, () => Task.FromResult(expectedResponse), CancellationToken.None);

            result.Value.Should().Be("ok");
        }

        [Fact]
        public async Task ValidationBehavior_Should_Throw_When_ValidationFails()
        {
            var validator = Substitute.For<IValidator<TestRequest>>();
            var failures = new List<ValidationFailure> { new("Field", "Required") };
            validator.ValidateAsync(Arg.Any<ValidationContext<TestRequest>>(), Arg.Any<CancellationToken>())
                .Returns(new ValidationResult(failures));

            var validators = new List<IValidator<TestRequest>> { validator };
            var behavior = new ValidationBehavior<TestRequest, TestResponse>(validators);
            var request = new TestRequest();

            await Assert.ThrowsAsync<ValidationException>(() =>
                behavior.Handle(request, () => Task.FromResult(new TestResponse()), CancellationToken.None));
        }

        public class TestRequest : IRequest<TestResponse> { }
        public class TestResponse { public string Value { get; set; } = ""; }
    }
}
