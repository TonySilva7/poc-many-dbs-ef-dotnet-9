using Microsoft.EntityFrameworkCore;

namespace MyManyDbs.Infra.Data.UnitOfWork;

/// <summary>
/// Implementação genérica do padrão Repository.
///
/// Esta classe implementa as operações comuns de acesso a dados para qualquer entidade.
/// O DbContext específico é passado como parâmetro genérico.
///
/// FLUXO DE FUNCIONAMENTO:
/// 1. Repository recebe o DbContext
/// 2. Usa DbSet<TEntity> para acessar os dados
/// 3. Retorna IQueryable para permitir queries lazy
/// 4. UnitOfWork chama SaveChanges() para persistir mudanças
/// </summary>
public class Repository<TEntity> : IRepository<TEntity>
    where TEntity : class
{
    /// <summary>
    /// Referência ao DbContext
    /// </summary>
    protected readonly DbContext _context;

    /// <summary>
    /// DbSet da entidade - representa a tabela no banco de dados
    /// </summary>
    protected readonly DbSet<TEntity> _dbSet;

    /// <summary>
    /// Construtor que recebe o DbContext
    /// </summary>
    public Repository(DbContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    /// <summary>
    /// Adiciona uma nova entidade ao contexto (em memória).
    /// A entidade será inserida no banco quando SaveChanges() for chamado.
    /// </summary>
    public void Add(TEntity entity)
    {
        _dbSet.Add(entity);
    }

    /// <summary>
    /// Adiciona múltiplas entidades de uma vez
    /// </summary>
    public void AddRange(IEnumerable<TEntity> entities)
    {
        _dbSet.AddRange(entities);
    }

    /// <summary>
    /// Marca uma entidade como modificada.
    /// O Entity Framework automaticamente detecta mudanças,
    /// mas este método força a atualização se necessário.
    /// </summary>
    public void Update(TEntity entity)
    {
        _dbSet.Update(entity);
    }

    /// <summary>
    /// Remove uma entidade do contexto.
    /// A entidade será deletada do banco quando SaveChanges() for chamado.
    /// </summary>
    public void Remove(TEntity entity)
    {
        _dbSet.Remove(entity);
    }

    /// <summary>
    /// Remove múltiplas entidades de uma vez
    /// </summary>
    public void RemoveRange(IEnumerable<TEntity> entities)
    {
        _dbSet.RemoveRange(entities);
    }

    /// <summary>
    /// Busca uma entidade pelo ID.
    /// Esta é uma busca síncrona - bloqueia a thread até completar.
    /// Use GetByIdAsync para operações não-bloqueantes.
    /// </summary>
    public TEntity? GetById(int id)
    {
        return _dbSet.Find(id);
    }

    /// <summary>
    /// Busca uma entidade pelo ID de forma assíncrona.
    /// Não bloqueia a thread - ideal para aplicações web.
    /// </summary>
    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
    }

    /// <summary>
    /// Retorna todas as entidades como IQueryable.
    /// IQueryable permite fazer queries adicionais antes de executar no banco.
    /// Exemplo: context.Books.GetAll().Where(b => b.Pages > 300).ToList()
    /// </summary>
    public IQueryable<TEntity> GetAll()
    {
        return _dbSet.AsQueryable();
    }

    /// <summary>
    /// Filtra entidades baseado em um predicado (função que retorna bool).
    /// Retorna IQueryable para permitir mais filtragens.
    /// </summary>
    public IQueryable<TEntity> Find(Func<TEntity, bool> predicate)
    {
        return _dbSet.Where(predicate).AsQueryable();
    }

    /// <summary>
    /// Conta o número total de entidades no banco.
    /// </summary>
    public int Count()
    {
        return _dbSet.Count();
    }

    /// <summary>
    /// Conta o número total de entidades de forma assíncrona.
    /// </summary>
    public async Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.CountAsync(cancellationToken);
    }

    /// <summary>
    /// Verifica se existe alguma entidade que atenda a condição.
    /// Útil para validações: "esse livro já existe?"
    /// </summary>
    public bool Any(Func<TEntity, bool> predicate)
    {
        return _dbSet.Any(predicate);
    }

    /// <summary>
    /// Verifica se existe alguma entidade de forma assíncrona.
    /// </summary>
    public async Task<bool> AnyAsync(
        Func<TEntity, bool> predicate,
        CancellationToken cancellationToken = default
    )
    {
        return await _dbSet.AnyAsync(e => predicate(e), cancellationToken);
    }
}
