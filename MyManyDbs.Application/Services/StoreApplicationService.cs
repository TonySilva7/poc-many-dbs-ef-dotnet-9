using MyManyDbs.Communication.DTOs;
using MyManyDbs.Domain.Entities;
using MyManyDbs.Infra.Data.UnitOfWork;

namespace MyManyDbs.Application.Services;

/// <summary>
/// Serviço de aplicação para operações com Lojas (Banco 2 - Livraria)
/// </summary>
public class StoreApplicationService
{
    private readonly IUnitOfWork _unitOfWork;

    public StoreApplicationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    /// <summary>
    /// Cria uma nova loja
    /// </summary>
    public async Task<StoreDTO> CreateStoreAsync(
        CreateStoreDTO createStoreDTO,
        CancellationToken cancellationToken = default
    )
    {
        if (string.IsNullOrWhiteSpace(createStoreDTO.Name))
            throw new ArgumentException("Nome da loja é obrigatório", nameof(createStoreDTO.Name));

        var store = new Store
        {
            Name = createStoreDTO.Name,
            Address = createStoreDTO.Address,
            City = createStoreDTO.City,
            CreatedAt = DateTime.UtcNow,
        };

        _unitOfWork.Stores.Add(store);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDTO(store);
    }

    /// <summary>
    /// Obtém uma loja pelo ID com seus produtos
    /// </summary>
    public async Task<StoreDTO?> GetStoreByIdAsync(
        int id,
        CancellationToken cancellationToken = default
    )
    {
        var store = await _unitOfWork.Stores.GetByIdAsync(id, cancellationToken);

        if (store == null)
            return null;

        var storeDTO = MapToDTO(store);

        // Carrega os produtos desta loja
        var productStores = _unitOfWork
            .ProductStores.GetAll()
            .Where(ps => ps.StoreId == id)
            .ToList();

        foreach (var ps in productStores)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(ps.ProductId, cancellationToken);
            if (product != null)
            {
                storeDTO.Products.Add(
                    new StoreProductDTO
                    {
                        ProductId = product.Id,
                        ProductTitle = product.Title,
                        ProductISBN = product.ISBN,
                        Price = product.Price,
                        StockQuantity = ps.StockQuantity,
                    }
                );
            }
        }

        return storeDTO;
    }

    /// <summary>
    /// Obtém todas as lojas
    /// </summary>
    public async Task<List<StoreDTO>> GetAllStoresAsync(
        CancellationToken cancellationToken = default
    )
    {
        var stores = _unitOfWork.Stores.GetAll().ToList();
        var result = new List<StoreDTO>();

        foreach (var store in stores)
        {
            var storeDTO = await GetStoreByIdAsync(store.Id, cancellationToken);
            if (storeDTO != null)
                result.Add(storeDTO);
        }

        return result;
    }

    /// <summary>
    /// Atualiza uma loja
    /// </summary>
    public async Task<StoreDTO> UpdateStoreAsync(
        int id,
        UpdateStoreDTO updateStoreDTO,
        CancellationToken cancellationToken = default
    )
    {
        var store = await _unitOfWork.Stores.GetByIdAsync(id, cancellationToken);

        if (store == null)
            throw new KeyNotFoundException($"Loja com ID {id} não encontrada");

        if (!string.IsNullOrWhiteSpace(updateStoreDTO.Name))
            store.Name = updateStoreDTO.Name;

        if (!string.IsNullOrWhiteSpace(updateStoreDTO.Address))
            store.Address = updateStoreDTO.Address;

        if (!string.IsNullOrWhiteSpace(updateStoreDTO.City))
            store.City = updateStoreDTO.City;

        store.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Stores.Update(store);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetStoreByIdAsync(id, cancellationToken) ?? MapToDTO(store);
    }

    /// <summary>
    /// Deleta uma loja
    /// </summary>
    public async Task DeleteStoreAsync(int id, CancellationToken cancellationToken = default)
    {
        var store = await _unitOfWork.Stores.GetByIdAsync(id, cancellationToken);

        if (store == null)
            throw new KeyNotFoundException($"Loja com ID {id} não encontrada");

        // Remove todos os produtos desta loja
        var productStores = _unitOfWork
            .ProductStores.GetAll()
            .Where(ps => ps.StoreId == id)
            .ToList();

        _unitOfWork.ProductStores.RemoveRange(productStores);

        // Remove a loja
        _unitOfWork.Stores.Remove(store);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Mapeia entidade Store para StoreDTO
    /// </summary>
    private static StoreDTO MapToDTO(Store store)
    {
        return new StoreDTO
        {
            Id = store.Id,
            Name = store.Name,
            Address = store.Address,
            City = store.City,
            Products = new List<StoreProductDTO>(),
        };
    }
}
