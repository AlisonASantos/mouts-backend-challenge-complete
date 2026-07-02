using Ambev.DeveloperEvaluation.Application.Commands.Sales;
using Ambev.DeveloperEvaluation.Application.Results.Sales;
using Ambev.DeveloperEvaluation.Application.Validations.Sales;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using StackExchange.Redis;

namespace Ambev.DeveloperEvaluation.Application.UseCases.Sales;

public class CreateSaleHandler : IRequestHandler<CreateSaleCommand, CreateSaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly ICartRepository _cartRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateSaleHandler> _logger;
    private readonly IDatabase _redisDatabase;

    public CreateSaleHandler(
        ISaleRepository saleRepository,
        ICartRepository cartRepository,
        IMapper mapper,
        ILogger<CreateSaleHandler> logger,
        IDatabase redisDatabase)
    {
        _saleRepository = saleRepository;
        _cartRepository = cartRepository;
        _mapper = mapper;
        _logger = logger;
        _redisDatabase = redisDatabase;
    }

    public async Task<CreateSaleResult> Handle(CreateSaleCommand command, CancellationToken cancellationToken)
    {
        var validator = new CreateSaleCommandValidator();
        var validationResult = await validator.ValidateAsync(command, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var sale = _mapper.Map<Sale>(command);
        sale.CreatedAt = DateTime.UtcNow;

        var nextNumber = await _saleRepository.GetNextSaleNumberAsync(cancellationToken);
        sale.SaleSequence = nextNumber;
        sale.SaleNumber = $"VENDA-{nextNumber:D6}";

        foreach (var item in sale.Items)
        {
            item.CalculateDiscount();
        }

        sale.CalculateTotalAmount();

        var createdSale = await _saleRepository.CreateAsync(sale, cancellationToken);

        if (command.CompanyId != Guid.Empty)
        {
            foreach (var item in command.Items)
            {
                var saleItem = createdSale.Items.FirstOrDefault(si => si.ProductId == item.ProductId);
                var cart = new Cart
                {
                    UserId = command.CustomerId,
                    ProductId = item.ProductId,
                    CompanyId = command.CompanyId,
                    BranchId = command.BranchId,
                    CartDate = DateTime.UtcNow,
                    QuantityOfProducts = item.Quantity,
                    Status = CartStatus.Created,
                    Product = null!,
                    Discount = saleItem?.Discount ?? 0,
                    OriginalTotalValue = item.Quantity * item.UnitPrice,
                    DiscountTotalValue = saleItem?.TotalAmount ?? (item.Quantity * item.UnitPrice),
                    TotalAmount = saleItem?.TotalAmount ?? (item.Quantity * item.UnitPrice)
                };

                try
                {
                    var redisKey = $"Cart:{cart.Id}";
                    await _redisDatabase.StringSetAsync(redisKey, JsonConvert.SerializeObject(cart), TimeSpan.FromMinutes(120));
                }
                catch { }

                await _cartRepository.CreateAsync(cart, cancellationToken);
            }
        }

        var saleEvent = new SaleCreatedEvent
        {
            SaleId = createdSale.Id,
            SaleNumber = createdSale.SaleNumber
        };
        _logger.LogInformation("Domain Event: SaleCreated - {@SaleCreatedEvent}", saleEvent);

        return _mapper.Map<CreateSaleResult>(createdSale);
    }
}
