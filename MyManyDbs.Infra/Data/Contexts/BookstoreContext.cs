using Microsoft.EntityFrameworkCore;
using MyManyDbs.Domain.Entities;

namespace MyManyDbs.Infra.Data.Contexts;

/// <summary>
/// DbContext para o segundo banco de dados: LIVRARIA
///
/// Este contexto gerencia entidades relacionadas a produtos (livros à venda) e lojas.
/// Demonstra outro relacionamento N:N com mapeamento explícito (ProductStore).
/// Também mostra dados adicionais no relacionamento como quantidade em estoque.
///
/// BENEFÍCIOS DO MAPEAMENTO EXPLÍCITO:
/// - Permite armazenar dados sobre o relacionamento (StockQuantity, AddedToStoreAt)
/// - Facilita queries complexas envolendo estes dados
/// - Deixa a lógica de negócio mais clara e explícita
/// </summary>
public class BookstoreContext : DbContext
{
    /// <summary>
    /// Construtor que recebe as opções de configuração do DbContext.
    /// Cada DbContext tem suas próprias opções (conexão, provedor, etc)
    /// </summary>
    public BookstoreContext(DbContextOptions<BookstoreContext> options)
        : base(options) { }

    /// <summary>
    /// DbSet<T> para Produtos (livros à venda)
    /// </summary>
    public DbSet<Product> Products { get; set; }

    /// <summary>
    /// DbSet<T> para Lojas (livrarias)
    /// </summary>
    public DbSet<Store> Stores { get; set; }

    /// <summary>
    /// DbSet<T> para o relacionamento N:N entre Produto e Loja
    /// </summary>
    public DbSet<ProductStore> ProductStores { get; set; }

    /// <summary>
    /// Método chamado ao criar o modelo (schema) do banco de dados.
    /// Aqui configuramos o mapeamento de entidades para tabelas e relacionamentos.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== CONFIGURAÇÃO DA ENTIDADE PRODUCT =====
        modelBuilder.Entity<Product>(entity =>
        {
            // Chave primária
            entity.HasKey(p => p.Id);

            // Propriedades obrigatórias
            entity
                .Property(p => p.Title)
                .IsRequired()
                .HasMaxLength(255)
                .HasComment("Título do livro sendo vendido");

            entity
                .Property(p => p.ISBN)
                .IsRequired()
                .HasMaxLength(20)
                .HasComment("ISBN único do livro");

            entity
                .Property(p => p.Price)
                .HasPrecision(18, 2) // 18 dígitos totais, 2 casas decimais
                .HasComment("Preço de venda do produto");

            // Índices para performance
            entity.HasIndex(p => p.ISBN).IsUnique();
            entity.HasIndex(p => p.Title);

            // Auditoria
            entity
                .Property(p => p.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .HasComment("Data de criação do produto");

            entity.Property(p => p.UpdatedAt).HasComment("Data da última modificação");
        });

        // ===== CONFIGURAÇÃO DA ENTIDADE STORE =====
        modelBuilder.Entity<Store>(entity =>
        {
            // Chave primária
            entity.HasKey(s => s.Id);

            // Propriedades obrigatórias
            entity
                .Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(255)
                .HasComment("Nome da loja/livraria");

            entity
                .Property(s => s.Address)
                .IsRequired()
                .HasMaxLength(500)
                .HasComment("Endereço da loja");

            entity
                .Property(s => s.City)
                .IsRequired()
                .HasMaxLength(100)
                .HasComment("Cidade onde está localizada");

            // Índices para buscas
            entity.HasIndex(s => s.Name);
            entity.HasIndex(s => s.City);

            // Auditoria
            entity
                .Property(s => s.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .HasComment("Data de criação do registro");

            entity.Property(s => s.UpdatedAt).HasComment("Data da última modificação");
        });

        // ===== CONFIGURAÇÃO DO RELACIONAMENTO N:N ENTRE PRODUCT E STORE =====
        // Usando a entidade de mapeamento explícito ProductStore
        modelBuilder.Entity<ProductStore>(entity =>
        {
            // Chave primária
            entity.HasKey(ps => ps.Id);

            // Propriedades adicionais do relacionamento
            entity
                .Property(ps => ps.StockQuantity)
                .HasComment("Quantidade em estoque deste produto nesta loja");

            entity
                .Property(ps => ps.AddedToStoreAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .HasComment("Data em que o produto foi adicionado ao estoque");

            entity
                .Property(ps => ps.LastStockUpdateAt)
                .HasComment("Data da última atualização de estoque");

            // ===== DEFINIÇÃO DAS CHAVES ESTRANGEIRAS =====

            // Relacionamento: Um produto está em muitas lojas
            entity
                .HasOne(ps => ps.Product)
                .WithMany(p => p.ProductStores)
                .HasForeignKey(ps => ps.ProductId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ProductStore_Product");

            // Relacionamento: Uma loja vende muitos produtos
            entity
                .HasOne(ps => ps.Store)
                .WithMany(s => s.ProductStores)
                .HasForeignKey(ps => ps.StoreId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ProductStore_Store");

            // Índice composto para garantir que um produto não aparece duas vezes no mesmo estoque de loja
            // Também melhora performance de buscas
            entity
                .HasIndex(ps => new { ps.ProductId, ps.StoreId })
                .IsUnique()
                .HasDatabaseName("IX_ProductStore_Unique");

            // Índice adicional para queries por loja
            entity.HasIndex(ps => ps.StoreId);
        });
    }
}
