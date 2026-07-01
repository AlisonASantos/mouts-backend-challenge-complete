using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Application.Validations.Carts;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.UseCases.Carts;

public class GetCartHandler : IRequestHandler<GetCartCommand, GetCartResult>
{
    private readonly ICartRepository _cartRepository;
    private readonly IBranchRepository _brachRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IUserRepository _userRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public GetCartHandler(IMapper mapper, ICartRepository cartRepository, IBranchRepository brachRepository, ICompanyRepository companyRepository, IUserRepository userRepository, IProductRepository productRepository)
    {
        _mapper = mapper;
        _cartRepository = cartRepository;
        _brachRepository = brachRepository;
        _companyRepository = companyRepository;
        _userRepository = userRepository;
        _productRepository = productRepository;
    }

    public async Task<GetCartResult> Handle(GetCartCommand request, CancellationToken cancellationToken)
    {
        var validator = new GetCartValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var cart = await _cartRepository.GetByIdAsync(request.Id, cancellationToken);

        cart.Branch = new Branch();
        cart.Branch.Company = new Company { Name = "", Cnpj = "", SocialReason = "" };
        cart.Product = new Product { Title = "", Price = 0 };
        cart.User = new User();

        cart.Branch = await _brachRepository.GetByIdAsync(cart.BranchId, cancellationToken);
        await _companyRepository.GetByIdAsync(cart.CompanyId, cancellationToken);     
        cart.Product = await _productRepository.GetByIdAsync(cart.ProductId, cancellationToken);      
        cart.User = await _userRepository.GetByIdAsync(cart.UserId, cancellationToken);

        if (cart == null)
            throw new KeyNotFoundException($"Cart with ID {request.Id} not found");

        return _mapper.Map<GetCartResult>(cart);
    }
}
