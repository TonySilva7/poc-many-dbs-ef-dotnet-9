namespace MyManyDbs.Domain.Entities;

/// <summary>
/// Entidade de mapeamento explícito para o relacionamento N:N entre Produto e Loja.
/// 
/// Este é o segundo exemplo de relacionamento N:N com mapeamento explícito.
/// Aqui armazenamos dados adicionais sobre a venda do produto em cada loja,
/// como a quantidade em estoque e a data em que o produto foi adicionado à loja.
/// </summary>
public class ProductStore
{
    /// <summary>
    /// Identificador único da associação
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Chave estrangeira para o produto
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Chave estrangeira para a loja
    /// </summary>
    public int StoreId { get; set; }

    /// <summary>
    /// Quantidade em estoque deste produto nesta loja.
    /// Este é um exemplo de dado adicional armazenado na tabela de junção.
    /// </summary>
    public int StockQuantity { get; set; }

    /// <summary>
    /// Referência de navegação para o produto
    /// Permite acessar as propriedades do produto a partir desta entidade
    /// </summary>
    public Product Product { get; set; } = null!;

    /// <summary>
    /// Referência de navegação para a loja
    /// Permite acessar as propriedades da loja a partir desta entidade
    /// </summary>
    public Store Store { get; set; } = null!;

    /// <summary>
    /// Data em que o produto foi adicionado ao estoque da loja
    /// </summary>
    public DateTime AddedToStoreAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Data da última atualização do estoque
    /// </summary>
    public DateTime? LastStockUpdateAt { get; set; }
}
