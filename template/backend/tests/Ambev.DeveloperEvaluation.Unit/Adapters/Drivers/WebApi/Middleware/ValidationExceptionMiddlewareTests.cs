using Ambev.DeveloperEvaluation.WebApi.Middleware;
using Ambev.DeveloperEvaluation.WebApi.Common;
using Ambev.DeveloperEvaluation.Common.Validation;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Middleware
{
    public class ValidationExceptionMiddlewareTests
    {
        [Fact]
        public async Task InvokeAsync_Should_CallNext_When_NoException()
        {
            // Arrange
            var context = new DefaultHttpContext();
            var middleware = new ValidationExceptionMiddleware((innerHttpContext) =>
            {
                innerHttpContext.Response.StatusCode = 200;
                return Task.CompletedTask;
            });

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(200, context.Response.StatusCode);
        }

        [Fact]
        public async Task InvokeAsync_Should_Return400_When_InvalidOperationException()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();
            var middleware = new ValidationExceptionMiddleware((innerHttpContext) =>
            {
                throw new InvalidOperationException("Unexpected error");
            });

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(400, context.Response.StatusCode);
        }

        [Fact]
        public async Task InvokeAsync_Should_Return404_When_KeyNotFoundException()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();
            var middleware = new ValidationExceptionMiddleware((innerHttpContext) =>
            {
                throw new KeyNotFoundException("Resource not found");
            });

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(404, context.Response.StatusCode);
        }

        [Fact]
        public async Task InvokeAsync_Should_Return400_When_ValidationException()
        {
            // Arrange
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();
            var middleware = new ValidationExceptionMiddleware((innerHttpContext) =>
            {
                throw new ValidationException("Validation failed");
            });

            // Act
            await middleware.InvokeAsync(context);

            // Assert
            Assert.Equal(400, context.Response.StatusCode);
        }
    }

}
