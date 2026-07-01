using Ambev.DeveloperEvaluation.Application.Commands.Carts;
using Ambev.DeveloperEvaluation.Application.Results.Carts;
using Ambev.DeveloperEvaluation.Application.Validations.Carts;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;

namespace Ambev.DeveloperEvaluation.Application.UseCases.Carts;

public class UpdateCartHandler : IRequestHandler<UpdateCartCommand, UpdateCartResult>
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public UpdateCartHandler(ICartRepository cartRepository, IProductRepository productRepository, IMapper mapper)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<UpdateCartResult> Handle(UpdateCartCommand command, CancellationToken cancellationToken)
    {
        var validator = new UpdateCartCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var existingCart = await _cartRepository.GetByIdAsync(command.Id, cancellationToken);
        if (existingCart == null)
            throw new KeyNotFoundException($"Cart with ID {command.Id} not found");

        var product = await _productRepository.GetByIdAsync(command.ProductId, cancellationToken);
        if (product == null)
            throw new InvalidOperationException("There isn't product registers.");

        existingCart.CompanyId = command.CompanyId;
        existingCart.BranchId = command.BranchId;
        existingCart.ProductId = command.ProductId;
        existingCart.QuantityOfProducts = command.QuantityOfProducts;
        existingCart.Status = command.Status;
        existingCart.Product = product;

        existingCart.Discount = 0;
        if (existingCart.QuantityOfProducts >= 4 && existingCart.QuantityOfProducts < 10)
            existingCart.Discount = 0.10m;
        else if (existingCart.QuantityOfProducts >= 10 && existingCart.QuantityOfProducts <= 20)
            existingCart.Discount = 0.20m;
        else if (existingCart.QuantityOfProducts > 20)
            throw new InvalidOperationException("Não é possível vender mais de 20 itens idênticos.");

        existingCart.OriginalTotalValue = existingCart.QuantityOfProducts * product.Price;
        existingCart.DiscountTotalValue = Math.Round(existingCart.OriginalTotalValue - existingCart.OriginalTotalValue * existingCart.Discount, 2);
        existingCart.TotalAmount = existingCart.DiscountTotalValue;

        var updatedCart = await _cartRepository.UpdateAsync(command.Id, existingCart, cancellationToken);

        return _mapper.Map<UpdateCartResult>(updatedCart);
    }
}
