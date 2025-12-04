namespace MyManyDbs.Communication.DTOs;

/// <summary>
/// DTO para Produto (Livraria)
/// </summary>
public class ProductDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public decimal Price { get; set; }
    
    /// <summary>
    /// Lista de lojas onde o produto é vendido com info de estoque
    /// </summary>
    public ICollection<ProductStoreDTO> Stores { get; set; } = new List<ProductStoreDTO>();
}

/// <summary>
/// DTO para criar um novo Produto
/// </summary>
public class CreateProductDTO
{
    public string Title { get; set; } = string.Empty;
    public string ISBN { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

/// <summary>
/// DTO para atualizar um Produto
/// </summary>
public class UpdateProductDTO
{
    public string? Title { get; set; }
    public string? ISBN { get; set; }
    public decimal? Price { get; set; }
}

/// <summary>
/// DTO para o relacionamento entre Produto e Loja
/// Inclui informações da loja e quantidade em estoque
/// </summary>
public class ProductStoreDTO
{
    public int StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string StoreCity { get; set; } = string.Empty;
    public int StockQuantity { get; set; }
    public DateTime AddedToStoreAt { get; set; }
}

/// <summary>
/// DTO para adicionar um produto a uma loja (com quantidade)
/// </summary>
public class AddProductToStoreDTO
{
    public int StoreId { get; set; }
    public int StockQuantity { get; set; }
}
