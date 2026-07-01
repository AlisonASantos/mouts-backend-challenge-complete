using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.WebApi.Features.Products.ListProducts;
using AutoMapper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Products.ListProducts
{
    public class ListProductsProfileTests
    {
        private readonly IMapper _mapper;

        public ListProductsProfileTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<ListProductsProfile>());
            _mapper = config.CreateMapper();
        }

        [Fact]
        public void Should_Map_ListProductsRequest_To_ListProductsCommand()
        {
            var request = new ListProductsRequest { Id = Guid.NewGuid() };

            // Apenas verifica se o mapeamento não lança exceção
            var command = _mapper.Map<ListProductsCommand>(request);

            Assert.NotNull(command);
            Assert.IsType<ListProductsCommand>(command);
        }

        [Fact]
        public void Should_Map_ListProductsResult_To_ListProductsResponse()
        {
            var result = new ListProductsResult
            {
                Id = Guid.NewGuid(),
                Title = "Product Test",
                Description = "Product Description",
                Price = 150.00m
            };

            var response = _mapper.Map<ListProductsResponse>(result);

            Assert.Equal(result.Id, response.Id);
            Assert.Equal(result.Title, response.Title);
            Assert.Equal(result.Description, response.Description);
            Assert.Equal(result.Price, response.Price);
        }
    }
}