using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.UpdateProducts;
using AutoMapper;
using FluentValidation.TestHelper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Products.UpdateProducts
{
    public class UpdateProductProfileTests
    {
        private readonly IMapper _mapper;

        public UpdateProductProfileTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<UpdateProductProfile>();
            });
            _mapper = config.CreateMapper();
        }

        [Fact]
        public void Should_Map_UpdateProductRequest_To_UpdateProductCommand()
        {
            var request = new UpdateProductRequest
            {
                Title = "Product A",
                Description = "Description A",
                Price = 123.45m
            };

            var command = _mapper.Map<UpdateProductCommand>(request);

            Assert.Equal(request.Title, command.Title);
            Assert.Equal(request.Description, command.Description);
            Assert.Equal(request.Price, command.Price);
        }

        [Fact]
        public void Should_Map_UpdateProductResult_To_UpdateProductResponse()
        {
            var result = new UpdateProductResult
            {
                Id = Guid.NewGuid(),
                Title = "Product B",
                Description = "Description B",
                Price = 987.65m
            };

            var response = _mapper.Map<UpdateProductResponse>(result);

            Assert.Equal(result.Id, response.Id);
            Assert.Equal(result.Title, response.Title);
            Assert.Equal(result.Description, response.Description);
            Assert.Equal(result.Price, response.Price);
        }
    }
}