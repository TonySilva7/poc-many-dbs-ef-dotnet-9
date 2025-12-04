namespace MyManyDbs.Infra.Data.UnitOfWork;

/// <summary>
/// Interface para o padrão Unit of Work.
/// 
/// PADRÃO UNIT OF WORK:
/// O Unit of Work é um padrão de design que centraliza todas as operações de banco de dados
/// em uma única transação. Isso garante que ou todas as operações são salvas ou nenhuma é.
/// 
/// BENEFÍCIOS:
/// - Transações explícitas: Controle total sobre quando os dados são persistidos
/// - Isolamento: Mudanças em múltiplas entidades são salvas juntas
/// - Consistência: Se algo falhar, tudo é revertido
/// - Simplicidade: Interface única para acessar todos os repositórios
/// 
/// FLUXO TÍPICO:
/// 1. UnitOfWork é criado
/// 2. Chamadas aos repositórios (BookRepository, AuthorRepository, etc)
/// 3. Chamada a SaveChangesAsync() para persistir tudo de uma vez
/// 4. Se erro: tudo é revertido automaticamente
/// </summary>
public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    /// <summary>
    /// Repositório para operações com Livros
    /// </summary>
    IRepository<Domain.Entities.Book> Books { get; }

    /// <summary>
    /// Repositório para operações com Autores
    /// </summary>
    IRepository<Domain.Entities.Author> Authors { get; }

    /// <summary>
    /// Repositório para operações com o relacionamento BookAuthor
    /// </summary>
    IRepository<Domain.Entities.BookAuthor> BookAuthors { get; }

    /// <summary>
    /// Repositório para operações com Produtos (Livraria)
    /// </summary>
    IRepository<Domain.Entities.Product> Products { get; }

    /// <summary>
    /// Repositório para operações com Lojas
    /// </summary>
    IRepository<Domain.Entities.Store> Stores { get; }

    /// <summary>
    /// Repositório para operações com o relacionamento ProductStore
    /// </summary>
    IRepository<Domain.Entities.ProductStore> ProductStores { get; }

    /// <summary>
    /// Repositório para operações com Logs de Auditoria
    /// </summary>
    IRepository<Domain.Entities.AuditLog> AuditLogs { get; }

    /// <summary>
    /// Persiste todas as mudanças pendentes no banco de dados de forma síncrona.
    /// Se houver erro, uma exceção é lançada e nenhuma mudança é salva.
    /// </summary>
    int SaveChanges();

    /// <summary>
    /// Persiste todas as mudanças pendentes no banco de dados de forma assíncrona.
    /// Se houver erro, uma exceção é lançada e nenhuma mudança é salva.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Inicia uma transação explícita.
    /// Útil quando você quer controle fino sobre múltiplas operações.
    /// </summary>
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Confirma a transação atual.
    /// </summary>
    Task CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Desfaz todas as mudanças da transação atual.
    /// </summary>
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
