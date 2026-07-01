using AutoMapper;
using MediatR;
using FluentValidation;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Application.Results.Products;
using Ambev.DeveloperEvaluation.Application.Commands.Products;
using Ambev.DeveloperEvaluation.Application.Validations.Products;

namespace Ambev.DeveloperEvaluation.Application.UseCases.Products
{
    public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, UpdateProductResult>
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly IPasswordHasher _passwordHasher;

        public UpdateProductHandler(IProductRepository productRepository, IMapper mapper, IPasswordHasher passwordHasher)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _passwordHasher = passwordHasher;
        }

        public async Task<UpdateProductResult> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
        {
            await ValidLogin(command, cancellationToken);

            var product = _mapper.Map<Product>(command);

            var updateProduct = await _productRepository.UpdateAsync(product.Id, product, cancellationToken);
            var result = _mapper.Map<UpdateProductResult>(updateProduct);

            return result;
        }

        private async Task ValidLogin(UpdateProductCommand command, CancellationToken cancellationToken)
        {
            var validator = new UpdateProductCommandValidator();
            var validationResult = await validator.ValidateAsync(command, cancellationToken);

            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }
            else if (validationResult.Errors.Any())
            {
                throw new ArgumentException($"{validationResult.Errors}");
            }
        }
    }
}