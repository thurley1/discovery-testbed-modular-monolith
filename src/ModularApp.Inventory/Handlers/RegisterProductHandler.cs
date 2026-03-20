using ModularApp.Common;
using ModularApp.Domain.Inventory;
using ModularApp.Inventory.Commands;

namespace ModularApp.Inventory.Handlers;

public class RegisterProductHandler
{
    private readonly IProductRepository _productRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterProductHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
    {
        _productRepository = productRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ProductId>> HandleAsync(RegisterProductCommand command, CancellationToken cancellationToken)
    {
        var existing = await _productRepository.GetBySkuAsync(command.Sku, cancellationToken);
        if (existing is not null)
            return Result<ProductId>.Failure($"Product with SKU '{command.Sku}' already exists.");

        var product = Product.Create(command.Sku, command.Name, command.InitialQuantity, command.ReorderThreshold);
        await _productRepository.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<ProductId>.Success(product.Id);
    }
}
