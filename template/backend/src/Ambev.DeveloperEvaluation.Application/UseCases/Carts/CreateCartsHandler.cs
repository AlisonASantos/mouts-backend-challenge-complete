using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Application.Validations.Carts;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace Ambev.DeveloperEvaluation.Application.UseCases.Carts;

public class CreateCartHandler : IRequestHandler<CreateCartCommand, CreateCartResult>
{
    private readonly ICartRepository _cartRepository;
    private readonly IBranchRepository _branchRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IDatabase _redisDatabase;

    public CreateCartHandler(IMapper mapper, ICartRepository cartRepository, IBranchRepository branchRepository, IProductRepository productRepository, IUserRepository userRepository, IDatabase redisDatabase, ICompanyRepository companyRepository)
    {
        _mapper = mapper;
        _cartRepository = cartRepository;
        _branchRepository = branchRepository;
        _productRepository = productRepository;
        _userRepository = userRepository;
        _redisDatabase = redisDatabase;
        _companyRepository = companyRepository;
    }

    public async Task<CreateCartResult> Handle(CreateCartCommand command, CancellationToken cancellationToken)
    {
        var validator = new CreateCartCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        try
        {
            Cart cart = await ValidatorCart(command, cancellationToken);

            var redisKey = $"Cart:{cart.Id}";
            if (cart.Status == CartStatus.Created)
            {
                await _redisDatabase.StringSetAsync(redisKey, JsonConvert.SerializeObject(cart), TimeSpan.FromMinutes(120));

                Cart? redisCart = await RedisCard(redisKey);

                return _mapper.Map<CreateCartResult>(redisCart);
            }
            else if (cart.Status == CartStatus.Confirm)
            {
                Cart? redisCart = await RedisCard(redisKey);

                redisCart.Branch = new Branch();
                redisCart.Product = new Product();
                redisCart.User = new User();

                var result = await _cartRepository.CreateAsync(redisCart, cancellationToken);

                return _mapper.Map<CreateCartResult>(result);
            }
            else
            {
                Cart? redisCart = await RedisCard(redisKey);
                cart.Status = CartStatus.Cancelled;

                var result = await _cartRepository.CreateAsync(redisCart, cancellationToken);
                return _mapper.Map<CreateCartResult>(redisCart);
            }
        }
        catch (Exception ex)
        {
            throw new ValidationException($"Erro ao processar o carrinho: {ex.Message}");
        }
    }

    private async Task<Cart> ValidatorCart(CreateCartCommand command, CancellationToken cancellationToken)
    {
        var cart = _mapper.Map<Cart>(command);

        //var teste = await _companyRepository.GetByIdAsync(command.CompanyId, cancellationToken);

        cart.Product = await _productRepository.GetByIdAsync(command.ProductId, cancellationToken);
        cart.Branch = await _branchRepository.GetByIdAsync(command.BranchId, cancellationToken);
        cart.User = await _userRepository.GetByIdAsync(command.UserId, cancellationToken);

        if (cart.Product == null)
        {
            throw new InvalidOperationException("There isn't product registers.");
        }

        if (cart.Branch == null)
        {
            throw new InvalidOperationException("There isn't branch registers.");
        }

        if (cart.User == null)
        {
            throw new InvalidOperationException("There isn't user registers.");
        }
       
        cart.TotalAmount = CalcularTotal(cart);
        return cart;
    }

    private async Task<Cart?> RedisCard(string redisKey)
    {
        var redisCartData = await _redisDatabase.StringGetAsync(redisKey);
        if (!redisCartData.HasValue)
        {
            throw new InvalidOperationException("Carrinho não encontrado no Redis.");
        }

        return JsonConvert.DeserializeObject<Cart>(redisCartData);
    }

    public decimal CalcularTotal(Cart cart)
    {
        decimal total = 0;
        cart.Discount = 0;

        if (cart.QuantityOfProducts < 4)
        {
            cart.Discount = 0;
        }
        else if (cart.QuantityOfProducts >= 4 && cart.QuantityOfProducts < 10)
        {
            cart.Discount = 0.10m;
        }
        else if (cart.QuantityOfProducts >= 10 && cart.QuantityOfProducts <= 20)
        {
            cart.Discount = 0.20m;
        }
        else if (cart.QuantityOfProducts > 20)
        {
            throw new InvalidOperationException("Não é possível vender mais de 20 itens idênticos.");
        }

        cart.OriginalTotalValue = cart.QuantityOfProducts * cart.Product.Price;
        cart.DiscountTotalValue = Math.Round(cart.OriginalTotalValue - cart.OriginalTotalValue * cart.Discount, 2);

        total += cart.DiscountTotalValue;
        return total;
    }
}
