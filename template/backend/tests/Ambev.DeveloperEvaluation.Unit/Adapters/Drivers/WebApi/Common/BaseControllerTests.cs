using Ambev.DeveloperEvaluation.WebApi.Common;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Common
{
    public class BaseControllerTests
    {
        private readonly TestableBaseController _controller;

        public BaseControllerTests()
        {
            _controller = new TestableBaseController();
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "123"),
                        new Claim(ClaimTypes.Email, "test@test.com")
                    }))
                }
            };
        }

        [Fact]
        public void Ok_WithData_Should_Return_ApiResponseWithData()
        {
            var result = _controller.TestOk("test-data");

            var okResult = Assert.IsType<OkObjectResult>(result);
            var apiResponse = Assert.IsType<ApiResponseWithData<string>>(okResult.Value);
            apiResponse.Success.Should().BeTrue();
            apiResponse.Data.Should().Be("test-data");
        }

        [Fact]
        public void BadRequest_WithMessage_Should_Return_ApiResponse()
        {
            var result = _controller.TestBadRequest("error message");

            var badResult = Assert.IsType<BadRequestObjectResult>(result);
            var apiResponse = Assert.IsType<ApiResponse>(badResult.Value);
            apiResponse.Success.Should().BeFalse();
            apiResponse.Message.Should().Be("error message");
        }

        [Fact]
        public void NotFound_WithMessage_Should_Return_ApiResponse()
        {
            var result = _controller.TestNotFound("not found");

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            var apiResponse = Assert.IsType<ApiResponse>(notFoundResult.Value);
            apiResponse.Success.Should().BeFalse();
            apiResponse.Message.Should().Be("not found");
        }

        [Fact]
        public void NotFound_WithDefault_Should_Return_DefaultMessage()
        {
            var result = _controller.TestNotFoundDefault();

            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            var apiResponse = Assert.IsType<ApiResponse>(notFoundResult.Value);
            apiResponse.Message.Should().Be("Resource not found");
        }

        [Fact]
        public void OkPaginated_Should_Return_PaginatedResponse()
        {
            var items = new List<string> { "a", "b", "c" };
            var pagedList = new PaginatedList<string>(items, 10, 1, 5);

            var result = _controller.TestOkPaginated(pagedList);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var outerResponse = Assert.IsType<ApiResponseWithData<PaginatedResponse<string>>>(okResult.Value);
            outerResponse.Success.Should().BeTrue();
            outerResponse.Data.CurrentPage.Should().Be(1);
            outerResponse.Data.TotalPages.Should().Be(2);
            outerResponse.Data.TotalCount.Should().Be(10);
        }

        [Fact]
        public void GetCurrentUserEmail_Should_Return_Email()
        {
            var email = _controller.TestGetCurrentUserEmail();
            email.Should().Be("test@test.com");
        }

        private class TestableBaseController : BaseController
        {
            public IActionResult TestOk<T>(T data) => Ok(data);
            public IActionResult TestBadRequest(string message) => BadRequest(message);
            public IActionResult TestNotFound(string message) => NotFound(message);
            public IActionResult TestNotFoundDefault() => NotFound();
            public IActionResult TestOkPaginated<T>(PaginatedList<T> list) => OkPaginated(list);
            public string TestGetCurrentUserEmail() => GetCurrentUserEmail();
        }
    }
}
