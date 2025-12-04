namespace MyManyDbs.Communication.DTOs;

/// <summary>
/// DTO para Loja (Livraria)
/// </summary>
public class StoreDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    
    /// <summary>
    /// Lista de produtos vendidos nesta loja com info de estoque
    /// </summary>
    public ICollection<StoreProductDTO> Products { get; set; } = new List<StoreProductDTO>();
}

/// <summary>
/// DTO para criar uma nova Loja
/// </summary>
public class CreateStoreDTO
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
}

/// <summary>
/// DTO para atualizar uma Loja
/// </summary>
public class UpdateStoreDTO
{
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
}

/// <summary>
/// DTO para mostrar um produto em uma loja
/// </summary>
public class StoreProductDTO
{
    public int ProductId { get; set; }
    public string ProductTitle { get; set; } = string.Empty;
    public string ProductISBN { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}
