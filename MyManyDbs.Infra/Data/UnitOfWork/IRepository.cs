namespace MyManyDbs.Infra.Data.UnitOfWork;

/// <summary>
/// Interface genérica para o padrão Repository.
///
/// PADRÃO REPOSITORY:
/// O Repository encapsula a lógica de acesso a dados, mantendo as queries
/// em um único lugar e facilitando mudanças futuras no banco de dados.
///
/// RESPONSABILIDADES DO REPOSITORY:
/// - CRUD (Create, Read, Update, Delete)
/// - Queries filtradas
/// - Lazy loading, eager loading, explicit loading
/// - Paginação
///
/// VANTAGEM: Lógica de acesso a dados fica isolada das regras de negócio
/// </summary>
public interface IRepository<TEntity>
    where TEntity : class
{
    /// <summary>
    /// Adiciona uma nova entidade ao repositório (não salva ainda).
    /// O SaveChanges() no UnitOfWork que persistirá no banco.
    /// </summary>
    void Add(TEntity entity);

    /// <summary>
    /// Adiciona múltiplas entidades de uma vez
    /// </summary>
    void AddRange(IEnumerable<TEntity> entities);

    /// <summary>
    /// Atualiza uma entidade existente
    /// </summary>
    void Update(TEntity entity);

    /// <summary>
    /// Remove uma entidade do repositório
    /// </summary>
    void Remove(TEntity entity);

    /// <summary>
    /// Remove múltiplas entidades de uma vez
    /// </summary>
    void RemoveRange(IEnumerable<TEntity> entities);

    /// <summary>
    /// Obtém uma entidade pelo ID de forma síncrona
    /// </summary>
    TEntity? GetById(int id);

    /// <summary>
    /// Obtém uma entidade pelo ID de forma assíncrona
    /// </summary>
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Obtém todas as entidades
    /// </summary>
    IQueryable<TEntity> GetAll();

    /// <summary>
    /// Obtém entidades que atendem a uma condição específica
    /// </summary>
    IQueryable<TEntity> Find(Func<TEntity, bool> predicate);

    /// <summary>
    /// Conta quantas entidades existem
    /// </summary>
    int Count();

    /// <summary>
    /// Conta quantas entidades existem de forma assíncrona
    /// </summary>
    Task<int> CountAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifica se alguma entidade existe que atenda a condição
    /// </summary>
    bool Any(Func<TEntity, bool> predicate);

    /// <summary>
    /// Verifica se alguma entidade existe que atenda a condição (assíncrono)
    /// </summary>
    Task<bool> AnyAsync(
        Func<TEntity, bool> predicate,
        CancellationToken cancellationToken = default
    );
}
