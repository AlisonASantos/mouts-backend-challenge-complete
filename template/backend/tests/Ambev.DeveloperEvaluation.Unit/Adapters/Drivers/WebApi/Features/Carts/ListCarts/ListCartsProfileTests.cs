using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.ListCarts;
using AutoMapper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Carts.ListCarts
{
    public class ListCartsProfileTests
    {
        private readonly IMapper _mapper;

        public ListCartsProfileTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<ListCartsProfile>());
            _mapper = config.CreateMapper();
        }

        [Fact]
        public void Should_Map_ListCartsRequest_To_ListCartsCommand()
        {
            var request = new ListCartsRequest { Id = Guid.NewGuid() };

            var command = _mapper.Map<ListCartsCommand>(request);

            Assert.NotNull(command);
        }

        [Fact]
        public void Should_Map_ListCartsResult_To_ListCartsResponse()
        {
            var result = new ListCartsResult
            {
                Id = Guid.NewGuid(),
                UserId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                CartDate = DateTime.UtcNow,
                TotalAmount = 99.9m,
                QuantityOfProducts = 5,
                Discount = 0.10m,
                DiscountTotalValue = 89.91m,
                OriginalTotalValue = 99.9m,
                Status = CartStatus.Created
            };

            var response = _mapper.Map<ListCartsResponse>(result);

            Assert.NotNull(response);
            Assert.Equal(result.Id, response.Id);
            Assert.Equal(result.TotalAmount, response.TotalAmount);
            Assert.Equal(result.QuantityOfProducts, response.QuantityOfProducts);
            Assert.Equal(result.Status, response.Status);
        }
    }
}
