using Microsoft.EntityFrameworkCore.Storage;
using MyManyDbs.Domain.Entities;
using MyManyDbs.Infra.Data.Contexts;

namespace MyManyDbs.Infra.Data.UnitOfWork;

/// <summary>
/// Implementação do padrão Unit of Work que integra os 3 bancos de dados.
///
/// COMO FUNCIONA:
/// 1. Recebe os 3 DbContexts (LibraryContext, BookstoreContext, AuditContext)
/// 2. Cria repositórios para cada entidade
/// 3. SaveChangesAsync() salva mudanças em TODOS os 3 bancos
/// 4. Transações garantem consistência entre múltiplos bancos
///
/// MÚLTIPLOS BANCOS - CONSIDERAÇÕES IMPORTANTES:
/// - Cada DbContext é uma conexão diferente
/// - SaveChangesAsync() salva cada contexto separadamente
/// - Para garantir atomicidade entre bancos, usamos transações distribuídas (se possível)
/// - Em produção, considere usar filas de mensagens para eventual consistency
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    // ===== DBCONTEXTS =====
    /// <summary>
    /// Contexto do primeiro banco de dados (Biblioteca)
    /// </summary>
    private readonly LibraryContext _libraryContext;

    /// <summary>
    /// Contexto do segundo banco de dados (Livraria)
    /// </summary>
    private readonly BookstoreContext _bookstoreContext;

    /// <summary>
    /// Contexto do terceiro banco de dados (Auditoria)
    /// </summary>
    private readonly AuditContext _auditContext;

    // ===== REPOSITÓRIOS DO BANCO 1 (BIBLIOTECA) =====
    /// <summary>
    /// Repositório para Livros
    /// </summary>
    private IRepository<Book>? _bookRepository;

    /// <summary>
    /// Repositório para Autores
    /// </summary>
    private IRepository<Author>? _authorRepository;

    /// <summary>
    /// Repositório para o relacionamento BookAuthor
    /// </summary>
    private IRepository<BookAuthor>? _bookAuthorRepository;

    // ===== REPOSITÓRIOS DO BANCO 2 (LIVRARIA) =====
    /// <summary>
    /// Repositório para Produtos
    /// </summary>
    private IRepository<Product>? _productRepository;

    /// <summary>
    /// Repositório para Lojas
    /// </summary>
    private IRepository<Store>? _storeRepository;

    /// <summary>
    /// Repositório para o relacionamento ProductStore
    /// </summary>
    private IRepository<ProductStore>? _productStoreRepository;

    // ===== REPOSITÓRIO DO BANCO 3 (AUDITORIA) =====
    /// <summary>
    /// Repositório para Logs de Auditoria
    /// </summary>
    private IRepository<AuditLog>? _auditLogRepository;

    // ===== TRANSAÇÕES =====
    /// <summary>
    /// Transações ativas dos 3 contextos
    /// </summary>
    private IDbContextTransaction? _libraryTransaction;
    private IDbContextTransaction? _bookstoreTransaction;
    private IDbContextTransaction? _auditTransaction;

    /// <summary>
    /// Construtor que injeta os 3 DbContexts.
    /// Cada contexto representa um banco de dados diferente.
    /// </summary>
    public UnitOfWork(
        LibraryContext libraryContext,
        BookstoreContext bookstoreContext,
        AuditContext auditContext
    )
    {
        _libraryContext = libraryContext ?? throw new ArgumentNullException(nameof(libraryContext));
        _bookstoreContext =
            bookstoreContext ?? throw new ArgumentNullException(nameof(bookstoreContext));
        _auditContext = auditContext ?? throw new ArgumentNullException(nameof(auditContext));
    }

    // ===== PROPRIEDADES DOS REPOSITÓRIOS =====
    // Estas propriedades usam lazy initialization:
    // O repositório só é criado quando primeira acessado.
    // Isso economiza memória se um repositório não é utilizado.

    public IRepository<Book> Books
    {
        get { return _bookRepository ??= new Repository<Book>(_libraryContext); }
    }

    public IRepository<Author> Authors
    {
        get { return _authorRepository ??= new Repository<Author>(_libraryContext); }
    }

    public IRepository<BookAuthor> BookAuthors
    {
        get { return _bookAuthorRepository ??= new Repository<BookAuthor>(_libraryContext); }
    }

    public IRepository<Product> Products
    {
        get { return _productRepository ??= new Repository<Product>(_bookstoreContext); }
    }

    public IRepository<Store> Stores
    {
        get { return _storeRepository ??= new Repository<Store>(_bookstoreContext); }
    }

    public IRepository<ProductStore> ProductStores
    {
        get { return _productStoreRepository ??= new Repository<ProductStore>(_bookstoreContext); }
    }

    public IRepository<AuditLog> AuditLogs
    {
        get { return _auditLogRepository ??= new Repository<AuditLog>(_auditContext); }
    }

    /// <summary>
    /// Salva as mudanças em todos os 3 bancos de dados de forma síncrona.
    ///
    /// FLUXO:
    /// 1. LibraryContext.SaveChanges() - salva mudanças em Livros e Autores
    /// 2. BookstoreContext.SaveChanges() - salva mudanças em Produtos e Lojas
    /// 3. AuditContext.SaveChanges() - salva mudanças em Logs
    ///
    /// Se algum falhar, uma exceção é lançada.
    /// Em produção, considere usar transações distribuídas para garantir atomicidade.
    /// </summary>
    public int SaveChanges()
    {
        int libraryChanges = _libraryContext.SaveChanges();
        int bookstoreChanges = _bookstoreContext.SaveChanges();
        int auditChanges = _auditContext.SaveChanges();

        // Retorna o total de mudanças em todos os contextos
        return libraryChanges + bookstoreChanges + auditChanges;
    }

    /// <summary>
    /// Salva as mudanças em todos os 3 bancos de dados de forma assíncrona.
    ///
    /// Esta é a versão assíncrona - não bloqueia a thread enquanto aguarda o banco.
    /// Ideal para aplicações web que precisam atender múltiplas requisições.
    ///
    /// TRATAMENTO DE ERROS:
    /// Se um SaveChangesAsync falhar, os anteriores já foram salvos.
    /// Em produção, considere usar uma fila de compensação para reverter mudanças.
    /// </summary>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        int libraryChanges = await _libraryContext.SaveChangesAsync(cancellationToken);
        int bookstoreChanges = await _bookstoreContext.SaveChangesAsync(cancellationToken);
        int auditChanges = await _auditContext.SaveChangesAsync(cancellationToken);

        return libraryChanges + bookstoreChanges + auditChanges;
    }

    /// <summary>
    /// Inicia transações explícitas nos 3 bancos de dados.
    ///
    /// QUANDO USAR:
    /// - Múltiplas operações que devem ser atômicas
    /// - Operações complexas envolvendo os 3 bancos
    /// - Quando você precisa de RollbackAsync
    ///
    /// IMPORTANTE: Transações distribuídas entre bancos diferentes
    /// podem não ser suportadas. Considere a arquitetura do seu banco.
    /// </summary>
    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _libraryTransaction = await _libraryContext.Database.BeginTransactionAsync(
            cancellationToken
        );
        _bookstoreTransaction = await _bookstoreContext.Database.BeginTransactionAsync(
            cancellationToken
        );
        _auditTransaction = await _auditContext.Database.BeginTransactionAsync(cancellationToken);
    }

    /// <summary>
    /// Confirma todas as transações ativas.
    ///
    /// IMPORTANTE: Este método NÃO chama SaveChangesAsync().
    /// Você deve chamar SaveChangesAsync() ANTES de chamar CommitAsync().
    ///
    /// FLUXO CORRETO:
    /// 1. await BeginTransactionAsync()
    /// 2. Faça suas operações (Add, Update, Remove)
    /// 3. await SaveChangesAsync() - Envia comandos SQL (mas não confirma)
    /// 4. await CommitAsync() - Confirma a transação no banco
    ///
    /// Exemplo:
    /// await _unitOfWork.BeginTransactionAsync();
    /// try {
    ///     _unitOfWork.Books.Add(book);
    ///     await _unitOfWork.SaveChangesAsync();  // Salva mas não commita
    ///     await _unitOfWork.CommitAsync();       // Confirma a transação
    /// }
    /// catch {
    ///     await _unitOfWork.RollbackAsync();     // Desfaz tudo
    /// }
    /// </summary>
    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Confirma as transações (NÃO salva de novo)
            if (_libraryTransaction != null)
                await _libraryTransaction.CommitAsync(cancellationToken);
            if (_bookstoreTransaction != null)
                await _bookstoreTransaction.CommitAsync(cancellationToken);
            if (_auditTransaction != null)
                await _auditTransaction.CommitAsync(cancellationToken);
        }
        catch
        {
            // Se algo der errado, faz rollback automático
            await RollbackAsync(cancellationToken);
            throw;
        }
        finally
        {
            // Limpa as transações
            _libraryTransaction?.Dispose();
            _bookstoreTransaction?.Dispose();
            _auditTransaction?.Dispose();
        }
    }

    /// <summary>
    /// Desfaz todas as transações ativas.
    /// Reverte todas as mudanças para o estado anterior.
    /// </summary>
    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_libraryTransaction != null)
            await _libraryTransaction.RollbackAsync(cancellationToken);
        if (_bookstoreTransaction != null)
            await _bookstoreTransaction.RollbackAsync(cancellationToken);
        if (_auditTransaction != null)
            await _auditTransaction.RollbackAsync(cancellationToken);
    }

    /// <summary>
    /// Libera os recursos dos 3 contextos.
    /// Chamado automaticamente pelo using statement.
    /// </summary>
    public void Dispose()
    {
        _libraryContext?.Dispose();
        _bookstoreContext?.Dispose();
        _auditContext?.Dispose();
    }

    /// <summary>
    /// Versão assíncrona do Dispose.
    /// Prefira usar esta versão em aplicações async.
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (_libraryContext != null)
            await _libraryContext.DisposeAsync();
        if (_bookstoreContext != null)
            await _bookstoreContext.DisposeAsync();
        if (_auditContext != null)
            await _auditContext.DisposeAsync();
    }
}
