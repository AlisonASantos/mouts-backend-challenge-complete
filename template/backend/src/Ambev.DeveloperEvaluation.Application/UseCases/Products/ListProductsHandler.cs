using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.UseCases.Products
{
    public class ListProductsHandler : IRequestHandler<ListProductsCommand, List<ListProductsResult>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;

        public ListProductsHandler(IProductRepository productRepository, IMapper mapper, IPasswordHasher passwordHasher)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<List<ListProductsResult>> Handle(ListProductsCommand command, CancellationToken cancellationToken)
        {
            var response = await _productRepository.ListAsync(cancellationToken);

            return _mapper.Map<List<ListProductsResult>>(response);
        }
    }
}
