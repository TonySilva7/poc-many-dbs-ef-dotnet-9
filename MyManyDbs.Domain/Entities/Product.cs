namespace MyManyDbs.Domain.Entities;

/// <summary>
/// Entidade de domínio para Produto (Livraria).
/// Representa um livro à venda em uma livraria.
/// Um produto pode ser vendido em múltiplas lojas (estoques N:N)
/// </summary>
public class Product
{
    /// <summary>
    /// Identificador único do produto
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Título do livro sendo vendido
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// ISBN do livro
    /// </summary>
    public string ISBN { get; set; } = string.Empty;

    /// <summary>
    /// Preço de venda do produto
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Coleção de relacionamentos N:N com lojas de estoque.
    /// Esta propriedade representa todas as lojas onde este produto é vendido.
    /// </summary>
    public ICollection<ProductStore> ProductStores { get; set; } = new List<ProductStore>();

    /// <summary>
    /// Data de criação do produto
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data da última modificação
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
