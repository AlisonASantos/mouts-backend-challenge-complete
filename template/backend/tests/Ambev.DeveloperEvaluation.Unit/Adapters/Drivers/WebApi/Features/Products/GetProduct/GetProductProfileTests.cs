using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProduct;
using AutoMapper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Products.GetProduct
{
    public class GetProductProfileTests
    {
        private readonly IMapper _mapper;

        public GetProductProfileTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<GetProductProfile>());
            _mapper = config.CreateMapper();
        }

        [Fact]
        public void Should_Map_GetProductRequest_To_GetProductCommand()
        {
            var request = new GetProductRequest { Id = Guid.NewGuid() };
            var command = _mapper.Map<GetProductCommand>(request);

            Assert.Equal(request.Id, command.Id);
        }

        [Fact]
        public void Should_Map_GetProductResult_To_GetProductResponse()
        {
            var result = new GetProductResult
            {
                Id = Guid.NewGuid(),
                Title = "Test Product",
                Description = "Test Description",
                Price = 99.99m
            };

            var response = _mapper.Map<GetProductResponse>(result);

            Assert.Equal(result.Id, response.Id);
            Assert.Equal(result.Title, response.Title);
            Assert.Equal(result.Description, response.Description);
            Assert.Equal(result.Price, response.Price);
        }
    }
}