namespace MyManyDbs.Domain.Entities;

/// <summary>
/// Entidade de domínio para Loja (Livraria).
/// Representa uma loja física que vende livros.
/// Uma loja pode vender múltiplos produtos (N:N com estoque)
/// </summary>
public class Store
{
    /// <summary>
    /// Identificador único da loja
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nome da loja
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Localização/Endereço da loja
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Cidade onde a loja está localizada
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Coleção de relacionamentos N:N com produtos.
    /// Esta propriedade representa todos os produtos que esta loja vende.
    /// </summary>
    public ICollection<ProductStore> ProductStores { get; set; } = new List<ProductStore>();

    /// <summary>
    /// Data de criação do registro
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data da última modificação
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}
