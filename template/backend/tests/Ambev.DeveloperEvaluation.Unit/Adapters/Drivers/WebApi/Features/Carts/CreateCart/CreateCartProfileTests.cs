using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.WebApi.Features.Carts.CreateCart;
using AutoMapper;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Adapters.Drivers.WebApi.Features.Carts.CreateCart
{
    public class CreateCartProfileTests
    {
        private readonly IMapper _mapper;

        public CreateCartProfileTests()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile<CreateCartProfile>());
            _mapper = config.CreateMapper();
        }

        [Fact]
        public void Should_Map_CreateCartRequest_To_CreateCartCommand()
        {
            var request = new CreateCartRequest
            {
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                QuantityOfProducts = 5,
                Status = CartStatus.Created
            };

            var command = _mapper.Map<CreateCartCommand>(request);

            Assert.Equal(request.CompanyId, command.CompanyId);
            Assert.Equal(request.BranchId, command.BranchId);
            Assert.Equal(request.ProductId, command.ProductId);
            Assert.Equal(request.QuantityOfProducts, command.QuantityOfProducts);
            Assert.Equal(request.Status, command.Status);
        }

        [Fact]
        public void Should_Map_CreateCartResult_To_CreateCartResponse()
        {
            var result = new CreateCartResult
            {
                Id = Guid.NewGuid(),
                CompanyId = Guid.NewGuid(),
                BranchId = Guid.NewGuid(),
                ProductId = Guid.NewGuid(),
                QuantityOfProducts = 3,
                Status = CartStatus.Created,
                User = new User(),
                Product = new Product(),
                Branch = new Branch { Id = Guid.NewGuid() }
            };

            var response = _mapper.Map<CreateCartResponse>(result);

            Assert.Equal(result.Id, response.Id);
            Assert.Equal(result.CompanyId, response.CompanyId);
            Assert.Equal(result.BranchId, response.BranchId);
            Assert.Equal(result.ProductId, response.ProductId);
            Assert.Equal(result.QuantityOfProducts, response.QuantityOfProducts);
            Assert.Equal(result.Status, response.Status);
        }
    }
}