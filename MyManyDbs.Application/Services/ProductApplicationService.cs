using MyManyDbs.Communication.DTOs;
using MyManyDbs.Domain.Entities;
using MyManyDbs.Infra.Data.UnitOfWork;

namespace MyManyDbs.Application.Services;

/// <summary>
/// Serviço de aplicação para operações com Produtos (Banco 2 - Livraria)
/// </summary>
public class ProductApplicationService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductApplicationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    /// <summary>
    /// Cria um novo produto
    /// </summary>
    public async Task<ProductDTO> CreateProductAsync(
        CreateProductDTO createProductDTO,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(createProductDTO.Title))
            throw new ArgumentException(
                "Título do produto é obrigatório",
                nameof(createProductDTO.Title)
            );

        if (createProductDTO.Price <= 0)
            throw new ArgumentException(
                "Preço deve ser maior que zero",
                nameof(createProductDTO.Price)
            );

        var product = new Product
        {
            Title = createProductDTO.Title,
            ISBN = createProductDTO.ISBN,
            Price = createProductDTO.Price,
            CreatedAt = DateTime.UtcNow,
        };

        _unitOfWork.Products.Add(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDTO(product);
    }

    /// <summary>
    /// Obtém um produto pelo ID com suas lojas
    /// </summary>
    public async Task<ProductDTO?> GetProductByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);

        if (product == null)
            return null;

        var productDTO = MapToDTO(product);

        // Carrega as lojas onde este produto é vendido
        var productStores = _unitOfWork
            .ProductStores.GetAll()
            .Where(ps => ps.ProductId == id)
            .ToList();

        foreach (var ps in productStores)
        {
            var store = await _unitOfWork.Stores.GetByIdAsync(ps.StoreId, cancellationToken);
            if (store != null)
            {
                productDTO.Stores.Add(
                    new ProductStoreDTO
                    {
                        StoreId = store.Id,
                        StoreName = store.Name,
                        StoreCity = store.City,
                        StockQuantity = ps.StockQuantity,
                        AddedToStoreAt = ps.AddedToStoreAt,
                    }
                );
            }
        }

        return productDTO;
    }

    /// <summary>
    /// Obtém todos os produtos
    /// </summary>
    public async Task<List<ProductDTO>> GetAllProductsAsync(
        CancellationToken cancellationToken = default
    )
    {
        var products = _unitOfWork.Products.GetAll().ToList();
        var result = new List<ProductDTO>();

        foreach (var product in products)
        {
            var productDTO = await GetProductByIdAsync(product.Id, cancellationToken);
            if (productDTO != null)
                result.Add(productDTO);
        }

        return result;
    }

    /// <summary>
    /// Atualiza um produto
    /// </summary>
    public async Task<ProductDTO> UpdateProductAsync(
        int id,
        UpdateProductDTO updateProductDTO,
        CancellationToken cancellationToken = default
    )
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);

        if (product == null)
            throw new KeyNotFoundException($"Produto com ID {id} não encontrado");

        if (!string.IsNullOrWhiteSpace(updateProductDTO.Title))
            product.Title = updateProductDTO.Title;

        if (!string.IsNullOrWhiteSpace(updateProductDTO.ISBN))
            product.ISBN = updateProductDTO.ISBN;

        if (updateProductDTO.Price.HasValue && updateProductDTO.Price > 0)
            product.Price = updateProductDTO.Price.Value;

        product.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetProductByIdAsync(id, cancellationToken) ?? MapToDTO(product);
    }

    /// <summary>
    /// Deleta um produto
    /// </summary>
    public async Task DeleteProductAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);

        if (product == null)
            throw new KeyNotFoundException($"Produto com ID {id} não encontrado");

        // Remove o produto de todas as lojas
        var productStores = _unitOfWork
            .ProductStores.GetAll()
            .Where(ps => ps.ProductId == id)
            .ToList();

        _unitOfWork.ProductStores.RemoveRange(productStores);

        // Remove o produto
        _unitOfWork.Products.Remove(product);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Adiciona um produto a uma loja (com quantidade em estoque).
    /// Este é um exemplo de operação envolvendo o relacionamento N:N ProductStore.
    /// </summary>
    public async Task AddProductToStoreAsync(
        int productId,
        AddProductToStoreDTO addProductDTO,
        CancellationToken cancellationToken = default
    )
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId, cancellationToken);
        if (product == null)
            throw new KeyNotFoundException($"Produto com ID {productId} não encontrado");

        var store = await _unitOfWork.Stores.GetByIdAsync(addProductDTO.StoreId, cancellationToken);
        if (store == null)
            throw new KeyNotFoundException($"Loja com ID {addProductDTO.StoreId} não encontrado");

        // Verifica se o produto já está nesta loja
        bool exists = _unitOfWork
            .ProductStores.GetAll()
            .Any(ps => ps.ProductId == productId && ps.StoreId == addProductDTO.StoreId);

        if (exists)
            throw new InvalidOperationException($"Este produto já está cadastrado nesta loja");

        // Cria o relacionamento N:N com quantidade em estoque
        var productStore = new ProductStore
        {
            ProductId = productId,
            StoreId = addProductDTO.StoreId,
            StockQuantity = addProductDTO.StockQuantity,
            AddedToStoreAt = DateTime.UtcNow,
        };

        _unitOfWork.ProductStores.Add(productStore);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Atualiza o estoque de um produto em uma loja
    /// </summary>
    public async Task UpdateStockAsync(
        int productId,
        int storeId,
        int newQuantity,
        CancellationToken cancellationToken = default
    )
    {
        var productStore = _unitOfWork
            .ProductStores.GetAll()
            .FirstOrDefault(ps => ps.ProductId == productId && ps.StoreId == storeId);

        if (productStore == null)
            throw new KeyNotFoundException($"Produto não encontrado nesta loja");

        productStore.StockQuantity = newQuantity;
        productStore.LastStockUpdateAt = DateTime.UtcNow;

        _unitOfWork.ProductStores.Update(productStore);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Remove um produto de uma loja
    /// </summary>
    public async Task RemoveProductFromStoreAsync(
        int productId,
        int storeId,
        CancellationToken cancellationToken = default
    )
    {
        var productStore = _unitOfWork
            .ProductStores.GetAll()
            .FirstOrDefault(ps => ps.ProductId == productId && ps.StoreId == storeId);

        if (productStore == null)
            throw new KeyNotFoundException($"Produto não está cadastrado nesta loja");

        _unitOfWork.ProductStores.Remove(productStore);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Mapeia entidade Product para ProductDTO
    /// </summary>
    private static ProductDTO MapToDTO(Product product)
    {
        return new ProductDTO
        {
            Id = product.Id,
            Title = product.Title,
            ISBN = product.ISBN,
            Price = product.Price,
            Stores = new List<ProductStoreDTO>(),
        };
    }
}
