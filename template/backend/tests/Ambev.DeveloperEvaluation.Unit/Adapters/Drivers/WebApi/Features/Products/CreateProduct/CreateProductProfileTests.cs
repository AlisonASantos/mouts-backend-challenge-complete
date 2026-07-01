using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct;
using AutoMapper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Products.CreateProduct
{
    public class CreateProductProfileTests
    {
        private readonly IMapper _mapper;

        public CreateProductProfileTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<CreateProductProfile>());
            _mapper = config.CreateMapper();
        }

        [Fact]
        public void Should_Map_CreateProductRequest_To_CreateProductCommand()
        {
            var request = new CreateProductRequest
            {
                Title = "Test Product",
                Description = "Test Description",
                Price = 99.99m
            };

            var command = _mapper.Map<CreateProductCommand>(request);

            Assert.Equal(request.Title, command.Title);
            Assert.Equal(request.Description, command.Description);
            Assert.Equal(request.Price, command.Price);
        }

        [Fact]
        public void Should_Map_CreateProductResult_To_CreateProductResponse()
        {
            var result = new CreateProductResult
            {
                Id = Guid.NewGuid(),
                Title = "Test Product",
                Description = "Test Description",
                Price = 99.99m
            };

            var response = _mapper.Map<CreateProductResponse>(result);

            Assert.Equal(result.Id, response.Id);
            Assert.Equal(result.Title, response.Title);
            Assert.Equal(result.Description, response.Description);
            Assert.Equal(result.Price, response.Price);
        }
    }
}