using Microsoft.EntityFrameworkCore;
using MyManyDbs.Domain.Entities;

namespace MyManyDbs.Infra.Data.Contexts;

/// <summary>
/// DbContext para o primeiro banco de dados: BIBLIOTECA
///
/// Este contexto gerencia entidades relacionadas a livros e autores.
/// Demonstra um relacionamento N:N com mapeamento explícito (BookAuthor).
///
/// CONCEITO IMPORTANTE:
/// Um DbContext é a ponte entre a aplicação e o banco de dados no Entity Framework.
/// Ele rastreia todas as alterações nas entidades e as persiste no banco quando SaveChanges() é chamado.
/// </summary>
public class LibraryContext : DbContext
{
    /// <summary>
    /// Construtor que recebe as opções de configuração do DbContext.
    /// O ASP.NET Core passa automaticamente as opções configuradas no Program.cs
    /// </summary>
    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options) { }

    /// <summary>
    /// DbSet<T> representa uma tabela no banco de dados.
    /// Cada DbSet permitirá fazer queries e operações CRUD.
    /// </summary>
    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<BookAuthor> BookAuthors { get; set; }

    /// <summary>
    /// Método chamado ao criar o modelo (schema) do banco de dados.
    /// Aqui configuramos o mapeamento de entidades para tabelas e relacionamentos.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== CONFIGURAÇÃO DA ENTIDADE BOOK =====
        modelBuilder.Entity<Book>(entity =>
        {
            // Chave primária
            entity.HasKey(b => b.Id);

            // Propriedades obrigatórias e seus tipos
            entity
                .Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(255)
                .HasComment("Título do livro");

            entity
                .Property(b => b.ISBN)
                .IsRequired()
                .HasMaxLength(20)
                .HasComment("ISBN único do livro");

            entity
                .Property(b => b.Description)
                .HasMaxLength(1000)
                .HasComment("Descrição do conteúdo");

            entity.Property(b => b.PublicationYear).HasComment("Ano de publicação");

            entity.Property(b => b.Pages).HasComment("Número total de páginas");

            // Índices para melhorar performance de buscas
            entity.HasIndex(b => b.ISBN).IsUnique();
            entity.HasIndex(b => b.Title);

            // Auditoria
            entity
                .Property(b => b.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .HasComment("Data de criação do registro");

            entity.Property(b => b.UpdatedAt).HasComment("Data da última modificação");
        });

        // ===== CONFIGURAÇÃO DA ENTIDADE AUTHOR =====
        modelBuilder.Entity<Author>(entity =>
        {
            // Chave primária
            entity.HasKey(a => a.Id);

            // Propriedades obrigatórias
            entity
                .Property(a => a.Name)
                .IsRequired()
                .HasMaxLength(255)
                .HasComment("Nome completo do autor");

            entity.Property(a => a.BirthDate).HasComment("Data de nascimento");

            entity
                .Property(a => a.Nationality)
                .IsRequired()
                .HasMaxLength(100)
                .HasComment("País de origem do autor");

            // Índice para buscas por nome
            entity.HasIndex(a => a.Name);

            // Auditoria
            entity
                .Property(a => a.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .HasComment("Data de criação do registro");

            entity.Property(a => a.UpdatedAt).HasComment("Data da última modificação");
        });

        // ===== CONFIGURAÇÃO DO RELACIONAMENTO N:N ENTRE BOOK E AUTHOR =====
        // Usando a entidade de mapeamento explícito BookAuthor
        modelBuilder.Entity<BookAuthor>(entity =>
        {
            // Chave primária
            entity.HasKey(ba => ba.Id);

            // Propriedade que armazena a ordem do autor no livro
            entity
                .Property(ba => ba.AuthorOrder)
                .HasComment("Ordem de aparição do autor no livro (1º, 2º, etc)");

            // ===== DEFINIÇÃO DAS CHAVES ESTRANGEIRAS =====

            // Relacionamento: Um livro tem muitos BookAuthors
            entity
                .HasOne(ba => ba.Book)
                .WithMany(b => b.BookAuthors)
                .HasForeignKey(ba => ba.BookId)
                .OnDelete(DeleteBehavior.Cascade) // Se deletar o livro, deleta suas associações
                .HasConstraintName("FK_BookAuthor_Book");

            // Relacionamento: Um autor tem muitos BookAuthors
            entity
                .HasOne(ba => ba.Author)
                .WithMany(a => a.BookAuthors)
                .HasForeignKey(ba => ba.AuthorId)
                .OnDelete(DeleteBehavior.Cascade) // Se deletar o autor, deleta suas associações
                .HasConstraintName("FK_BookAuthor_Author");

            // Índice composto para garantir que um livro não tenha o mesmo autor duas vezes
            // Também melhora performance de buscas por livro/autor
            entity
                .HasIndex(ba => new { ba.BookId, ba.AuthorId })
                .IsUnique()
                .HasDatabaseName("IX_BookAuthor_Unique");

            // Auditoria
            entity
                .Property(ba => ba.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()")
                .HasComment("Data de criação da associação");
        });
    }
}
