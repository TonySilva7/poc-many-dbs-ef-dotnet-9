# Padrões e Conceitos Educativos

Este documento explica os padrões de design e conceitos implementados neste projeto.

## 📌 Índice

1. [Unit of Work](#unit-of-work)
2. [Repository Pattern](#repository-pattern)
3. [Data Transfer Objects (DTOs)](#data-transfer-objects)
4. [Domain-Driven Design (DDD)](#domain-driven-design)
5. [Relacionamentos N:N](#relacionamentos-nn)
6. [Dependency Injection](#dependency-injection)

---

## Unit of Work

### O que é?

O padrão Unit of Work mantém uma lista de objetos (entidades) afetadas por uma transação de negócio e coordena a escrita dessas mudanças no banco de dados.

### Problema que resolve

**Sem Unit of Work:**
```csharp
// Múltiplos SaveChanges() - cada um é uma transação separada!
bookContext.Books.Add(book);
bookContext.SaveChanges();  // ❌ Primeira transação

bookstoreContext.Products.Add(product);
bookstoreContext.SaveChanges();  // ❌ Segunda transação

// Se algo falhar entre as transações, fica inconsistente
```

**Com Unit of Work:**
```csharp
// Um único SaveChanges() - tudo ou nada
unitOfWork.Books.Add(book);
unitOfWork.Products.Add(product);
await unitOfWork.SaveChangesAsync();  // ✅ Transação atômica

// Se algo falhar, nada é salvo
```

### Como funciona neste projeto

```csharp
// Interface centraliza acesso aos repositórios
public interface IUnitOfWork
{
    IRepository<Book> Books { get; }
    IRepository<Product> Products { get; }
    IRepository<AuditLog> AuditLogs { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

// Implementação coordena os 3 contextos
public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryContext _libraryContext;
    private readonly BookstoreContext _bookstoreContext;
    private readonly AuditContext _auditContext;
    
    // SaveChanges() persiste em TODOS os 3 bancos
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        int libraryChanges = await _libraryContext.SaveChangesAsync(cancellationToken);
        int bookstoreChanges = await _bookstoreContext.SaveChangesAsync(cancellationToken);
        int auditChanges = await _auditContext.SaveChangesAsync(cancellationToken);
        
        return libraryChanges + bookstoreChanges + auditChanges;
    }
}
```

### Benefícios

✅ Consistência - Todas as mudanças são salvas juntas  
✅ Isolamento - Múltiplos contextos trabalham como um  
✅ Transações - Rollback automático se algo falhar  
✅ Simplicidade - Interface única ao invés de múltiplos SaveChanges()  

---

## Repository Pattern

### O que é?

O padrão Repository encapsula a lógica de acesso a dados, criando uma abstração entre a camada de negócio e a camada de dados.

### Problema que resolve

**Sem Repository:**
```csharp
// Lógica de dados espalhada pela aplicação
public class BookService
{
    public async Task<BookDTO> GetBookAsync(int id)
    {
        // ❌ Detalhes do EF vazam para o serviço
        var book = await _context.Books
            .Include(b => b.BookAuthors)
            .ThenInclude(ba => ba.Author)
            .FirstOrDefaultAsync(b => b.Id == id);
        
        return MapToDTO(book);
    }
}
```

**Com Repository:**
```csharp
// Lógica de dados encapsulada
public class BookService
{
    public async Task<BookDTO> GetBookAsync(int id)
    {
        // ✅ Lógica de acesso a dados isolada
        var book = await _bookRepository.GetByIdAsync(id);
        return MapToDTO(book);
    }
}

// Interface
public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(int id);
    IQueryable<TEntity> GetAll();
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
}

// Implementação
public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly DbContext _context;
    protected readonly DbSet<TEntity> _dbSet;
    
    public async Task<TEntity?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }
    
    public IQueryable<TEntity> GetAll()
    {
        return _dbSet.AsQueryable();
    }
}
```

### Benefícios

✅ Desacoplamento - Lógica de dados isolada  
✅ Testabilidade - Fácil mockar o repositório  
✅ Reusabilidade - Mesmo código para todas as entidades  
✅ Manutenibilidade - Mudanças no acesso a dados afetam apenas um lugar  

---

## Data Transfer Objects

### O que é?

DTOs são objetos simplificados usados para transferir dados entre camadas, sem expor as entidades de domínio.

### Problema que resolve

**Sem DTOs:**
```csharp
// ❌ Expõe estrutura interna
[HttpGet("{id}")]
public async Task<Book> GetBook(int id)
{
    return await _bookRepository.GetByIdAsync(id);
}

// Problema: Cliente recebe TODAS as properties, incluindo as que não deveria
// Se mudar a entidade, quebra a API
// Sem validação entre domínio e retorno
```

**Com DTOs:**
```csharp
// ✅ Retorna apenas o necessário
[HttpGet("{id}")]
public async Task<BookDTO> GetBook(int id)
{
    var book = await _bookRepository.GetByIdAsync(id);
    return MapToDTO(book);  // Conversão controlada
}

// Entidade de domínio
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string ISBN { get; set; }
    public DateTime CreatedAt { get; set; }  // ❌ Não exposto
    public DateTime? UpdatedAt { get; set; }  // ❌ Não exposto
}

// DTO para resposta
public class BookDTO
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string ISBN { get; set; }
    // ✅ Apenas o que o cliente precisa
}

// DTO para criação
public class CreateBookDTO
{
    public string Title { get; set; }
    public string ISBN { get; set; }
    // ✅ Apenas o que o cliente fornece
}
```

### Benefícios

✅ Segurança - Não expõe dados internos  
✅ Flexibilidade - Estrutura de retorno diferente da entidade  
✅ Validação - DTOs podem ter validações específicas  
✅ Compatibilidade - Muda DTO sem afetar entidade  

---

## Domain-Driven Design

### O que é?

DDD é uma abordagem que coloca o domínio de negócio no centro do design, usando a linguagem do negócio no código.

### Camadas no projeto

```
┌─────────────────────────────────┐
│  API (Controllers)              │  ← Recebe HTTP, retorna JSON
│  Apenas routing e HTTP stuff    │
├─────────────────────────────────┤
│  Application (Services)         │  ← Lógica de negócio orquestra
│  Processa requisições           │     repositórios e entidades
├─────────────────────────────────┤
│  Domain (Entities)              │  ← Core - Entidades de negócio
│  Regras de negócio              │     sem dependências externas
├─────────────────────────────────┤
│  Infrastructure (DbContext)     │  ← Detalhes de implementação
│  EF Core, Repository, SQL       │     BD, ORM, frameworks
└─────────────────────────────────┘
```

### Fluxo de uma requisição

```
Cliente
  ↓
[API] Requisição HTTP → BookDTO
  ↓
[Application] BookApplicationService
  ├─ Valida dados de negócio
  ├─ Chama repositórios via Unit of Work
  ├─ Aplica regras de negócio
  ├─ Converte para DTO
  ↓
[Domain] Book Entity
  ├─ Represente conceito de "Livro"
  ├─ Sem conhecimento de HTTP ou BD
  ↓
[Infra] LibraryContext + Repository
  ├─ Persiste no banco de dados
  ├─ Mapeia entidades para tabelas
  ↓
Banco de Dados
  ↓
[Infra] Carrega dados
  ↓
[Domain] Entidades são populadas
  ↓
[Application] Converte para DTO
  ↓
[API] Retorna JSON
  ↓
Cliente
```

### Benefícios

✅ Clareza - Código reflete a linguagem do negócio  
✅ Separação - Cada camada tem responsabilidade clara  
✅ Testabilidade - Fácil testar lógica sem BD ou HTTP  
✅ Manutenibilidade - Mudanças no negócio afetam apenas o domínio  

---

## Relacionamentos N:N

### Implícito vs Explícito

#### ❌ Mapeamento Implícito (sem entidade de junção)
```csharp
// Entidades
public class Book
{
    public ICollection<Author> Authors { get; set; }
}

public class Author
{
    public ICollection<Book> Books { get; set; }
}

// EF cria tabela BookAuthor automaticamente
// Problema: Não consegue armazenar dados sobre o relacionamento
```

#### ✅ Mapeamento Explícito (com entidade de junção)
```csharp
// Entidades
public class Book
{
    public ICollection<BookAuthor> BookAuthors { get; set; }
}

public class Author
{
    public ICollection<BookAuthor> BookAuthors { get; set; }
}

// Entidade de junção
public class BookAuthor
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int AuthorId { get; set; }
    public int AuthorOrder { get; set; }  // ← Dado adicional!
    
    public Book Book { get; set; }
    public Author Author { get; set; }
}

// Configuração no DbContext
modelBuilder.Entity<BookAuthor>(entity =>
{
    entity.HasKey(ba => ba.Id);
    
    entity.HasOne(ba => ba.Book)
        .WithMany(b => b.BookAuthors)
        .HasForeignKey(ba => ba.BookId)
        .OnDelete(DeleteBehavior.Cascade);
    
    entity.HasOne(ba => ba.Author)
        .WithMany(a => a.BookAuthors)
        .HasForeignKey(ba => ba.AuthorId)
        .OnDelete(DeleteBehavior.Cascade);
    
    entity.HasIndex(ba => new { ba.BookId, ba.AuthorId }).IsUnique();
});
```

### Quando usar cada uma

| Aspecto | Implícito | Explícito |
|---------|-----------|-----------|
| Dados no relacionamento | ❌ Não | ✅ Sim |
| Simplicidade | ✅ Sim | ❌ Mais complexo |
| Queries complexas | ❌ Difícil | ✅ Fácil |
| Lógica de negócio | ❌ Difícil | ✅ Fácil |
| Auditoria | ❌ Impossível | ✅ Possível |

**Neste projeto:** Usamos Explícito porque:
- BookAuthor armazena `AuthorOrder` (ordem de aparição)
- ProductStore armazena `StockQuantity` e datas
- Permite lógica de negócio sobre o relacionamento

---

## Dependency Injection

### O que é?

Dependency Injection (DI) é um padrão que fornece as dependências de uma classe em vez da classe criar suas próprias.

### Problema que resolve

**Sem DI:**
```csharp
// ❌ Classe cria suas próprias dependências
public class BookApplicationService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public BookApplicationService()
    {
        // ❌ Acoplamento forte - difícil testar
        _unitOfWork = new UnitOfWork(
            new LibraryContext(),
            new BookstoreContext(),
            new AuditContext()
        );
    }
}
```

**Com DI:**
```csharp
// ✅ Dependências são injetadas
public class BookApplicationService
{
    private readonly IUnitOfWork _unitOfWork;
    
    // ✅ Recebe a dependência pronta
    public BookApplicationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
}

// Registra no container
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<BookApplicationService>();

// ASP.NET cria e injeta automaticamente
public class BooksController
{
    public BooksController(BookApplicationService bookService)
    {
        // ✅ Recebe injetado automaticamente
    }
}
```

### Benefícios

✅ Testabilidade - Fácil mockar dependências  
✅ Flexibilidade - Trocar implementações sem mudar código  
✅ Desacoplamento - Classes não dependem de criação de dependências  
✅ Manutenibilidade - Mudanças centralizadas no container  

### Escopos no projeto

```csharp
// AddScoped - Uma instância por requisição HTTP
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<BookApplicationService>();

// Isso significa:
// Request 1 → Cria UnitOfWork 1 (compartilha com todos os serviços)
// Request 2 → Cria UnitOfWork 2 (nova instância)
// Após Request → Dispose automaticamente
```

---

## Boas Práticas Demonstradas

### 1. Async/Await
```csharp
// ✅ Operações assíncronas não bloqueiam thread
public async Task<BookDTO> GetBookAsync(int id)
{
    return await _bookService.GetBookByIdAsync(id);
}

// ❌ Evita
public BookDTO GetBook(int id)
{
    return _bookService.GetBookById(id).Result;  // Bloqueia!
}
```

### 2. Validações em Camadas
```csharp
// Validação de entrada (DTO)
public class CreateBookDTO
{
    [Required]
    [StringLength(255)]
    public string Title { get; set; }
}

// Validação de negócio (Service)
if (createBookDTO.Pages <= 0)
    throw new ArgumentException("Número de páginas deve ser positivo");

// Validação de integridade (EF)
entity.Property(b => b.Title)
    .IsRequired()
    .HasMaxLength(255);
```

### 3. Tratamento de Exceções
```csharp
try
{
    await _bookService.CreateBookAsync(dto);
}
catch (ArgumentException ex)
{
    return BadRequest(new { message = ex.Message });
}
catch (InvalidOperationException ex)
{
    return BadRequest(new { message = ex.Message });
}
catch (KeyNotFoundException ex)
{
    return NotFound(new { message = ex.Message });
}
```

### 4. CancellationToken
```csharp
// ✅ Permite cancelar operações longas
public async Task<BookDTO> GetBookAsync(
    int id,
    CancellationToken cancellationToken = default)
{
    return await _bookRepository.GetByIdAsync(id, cancellationToken);
}
```

---

## Resumo

Este projeto demonstra como integrar múltiplos bancos de dados mantendo:
- **Separação de responsabilidades** (DDD em camadas)
- **Padrões de design** (Unit of Work, Repository, DTO)
- **Boas práticas** (Async, validações, tratamento de erros)
- **Código limpo** (Nomes significativos, documentação)
- **Facilidade de manutenção** (Desacoplado, testável)

Tudo comentado para fins educativos! 📚
