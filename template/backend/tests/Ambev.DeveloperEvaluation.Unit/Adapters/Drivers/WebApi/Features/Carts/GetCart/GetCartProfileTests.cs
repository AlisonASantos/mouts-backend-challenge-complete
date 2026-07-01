using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.GetCart;
using AutoMapper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Carts.GetCart
{
    public class GetCartProfileTests
    {
        private readonly IMapper _mapper;

        public GetCartProfileTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<GetCartProfile>());
            _mapper = config.CreateMapper();
        }

        [Fact]
        public void Should_Map_Guid_To_GetCartCommand()
        {
            var id = Guid.NewGuid();

            var command = _mapper.Map<GetCartCommand>(id);

            Assert.NotNull(command);
            Assert.Equal(id, command.Id);
        }

        [Fact]
        public void Should_Map_GetCartResult_To_GetCartResponse()
        {
            var result = new GetCartResult
            {
                UserId = Guid.NewGuid(),
                CompanyId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                TotalAmount = 120,
                QuantityOfProducts = 4,
                Status = CartStatus.Confirm,
                User = new User(),
                Product = new Product(),
                Branch = new Branch()
            };

            var response = _mapper.Map<GetCartResponse>(result);

            Assert.NotNull(response);
            Assert.Equal(result.UserId, response.UserId);
            Assert.Equal(result.CompanyId, response.CompanyId);
            Assert.Equal(result.ProductId, response.ProductId);
            Assert.Equal(result.TotalAmount, response.TotalAmount);
            Assert.Equal(result.QuantityOfProducts, response.QuantityOfProducts);
            Assert.Equal(result.Status, response.Status);
        }
    }
}