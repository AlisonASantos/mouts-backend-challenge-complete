using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.UseCases.Carts
{
    public class ListCartsHandler : IRequestHandler<ListCartsCommand, List<ListCartsResult>>
    {
        private readonly ICartRepository _cartRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;

        public ListCartsHandler(ICartRepository cartRepository, IMapper mapper, IPasswordHasher passwordHasher)
        {
            _cartRepository = cartRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<List<ListCartsResult>> Handle(ListCartsCommand command, CancellationToken cancellationToken)
        {
            var response = await _cartRepository.ListAsync(cancellationToken);

            return _mapper.Map<List<ListCartsResult>>(response);
        }
    }
}
