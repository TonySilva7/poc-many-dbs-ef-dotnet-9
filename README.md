# MyManyDbs - Projeto Educativo de Múltiplos Bancos de Dados

Um projeto em ASP.NET Core 9 que demonstra a integração de **3 bancos de dados diferentes** usando Entity Framework Core com o padrão **Unit of Work**.

## 📚 Domínio do Projeto

O projeto usa um domínio de **Biblioteca e Livraria**:

### 🏛️ Banco 1: Library (Biblioteca)
Gerencia livros e autores com relacionamento N:N explícito:
- **Book** - Livro com título, ISBN, descrição, páginas, ano de publicação
- **Author** - Autor com nome, data de nascimento, nacionalidade
- **BookAuthor** - Tabela de mapeamento que armazena a ordem dos autores

### 🏪 Banco 2: Bookstore (Livraria)
Gerencia produtos à venda e lojas com relacionamento N:N:
- **Product** - Livro à venda com título, ISBN, preço
- **Store** - Loja física com nome, endereço, cidade
- **ProductStore** - Tabela de mapeamento com quantidade em estoque

### 📋 Banco 3: Audit (Auditoria)
Registra todas as operações:
- **AuditLog** - Log de todas as ações (Create, Update, Delete) com dados antigos/novos

## 🏗️ Arquitetura DDD em Camadas

```
┌─────────────────────────────────────┐
│   API (Controllers) - Presentation   │
├─────────────────────────────────────┤
│ Application (Services) - Business    │
├─────────────────────────────────────┤
│ Domain (Entities) - Core             │
├─────────────────────────────────────┤
│ Infra (DbContext, Repository) - Data │
└─────────────────────────────────────┘
```

### 📦 Projetos

- **MyManyDbs.API** - Controladores e configuração da API
- **MyManyDbs.Application** - Serviços de aplicação com lógica de negócio
- **MyManyDbs.Domain** - Entidades de domínio
- **MyManyDbs.Infra** - DbContexts, Repositórios, Unit of Work
- **MyManyDbs.Communication** - DTOs para transferência de dados
- **MyManyDbs.Exceptions** - Exceções customizadas
- **MyManyDbs.Infra** - Infraestrutura de dados

## 🔑 Conceitos-Chave Demonstrados

### 1. Múltiplos DbContexts
Cada banco de dados tem seu próprio `DbContext`:
```csharp
// Banco 1 - Biblioteca
public class LibraryContext : DbContext { }

// Banco 2 - Livraria
public class BookstoreContext : DbContext { }

// Banco 3 - Auditoria
public class AuditContext : DbContext { }
```

### 2. Relacionamentos N:N com Mapeamento Explícito
Ao invés de deixar o EF criar tabelas de junção implicitamente, criamos entidades explícitas:

```csharp
// Entidade de mapeamento explícito para Livro-Autor
public class BookAuthor
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public int AuthorId { get; set; }
    public int AuthorOrder { get; set; } // Dado adicional!
    
    public Book Book { get; set; }
    public Author Author { get; set; }
}

// Entidade de mapeamento explícito para Produto-Loja
public class ProductStore
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int StoreId { get; set; }
    public int StockQuantity { get; set; } // Dado adicional!
    
    public Product Product { get; set; }
    public Store Store { get; set; }
}
```

**Por que usar mapeamento explícito?**
- Permite armazenar dados sobre o relacionamento
- Facilita queries complexas
- Deixa a lógica mais clara e explícita

### 3. Padrão Unit of Work
Centraliza todas as operações de múltiplos repositórios em uma única transação:

```csharp
public interface IUnitOfWork : IDisposable, IAsyncDisposable
{
    // Repositórios dos 3 bancos
    IRepository<Book> Books { get; }
    IRepository<Author> Authors { get; }
    IRepository<Product> Products { get; }
    IRepository<Store> Stores { get; }
    IRepository<AuditLog> AuditLogs { get; }
    
    // Salva tudo de uma vez
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    
    // Controle de transações
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
```

### 4. Padrão Repository Genérico
Interface única que funciona com qualquer entidade:

```csharp
public interface IRepository<TEntity> where TEntity : class
{
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    
    Task<TEntity?> GetByIdAsync(int id);
    IQueryable<TEntity> GetAll();
    Task<int> CountAsync();
    Task<bool> AnyAsync(Func<TEntity, bool> predicate);
    // ... mais métodos
}
```

### 5. Data Transfer Objects (DTOs)
Desacoplam a API da estrutura interna do domínio:

```csharp
// Request DTO
public class CreateBookDTO
{
    public string Title { get; set; }
    public string ISBN { get; set; }
    public int PublicationYear { get; set; }
}

// Response DTO
public class BookDTO
{
    public int Id { get; set; }
    public string Title { get; set; }
    public ICollection<BookAuthorDTO> Authors { get; set; }
}
```

## 🔌 Configuração

### appsettings.json
```json
{
  "ConnectionStrings": {
    "LibraryConnection": "Server=.;Database=LibraryDb;Trusted_Connection=true;",
    "BookstoreConnection": "Server=.;Database=BookstoreDb;Trusted_Connection=true;",
    "AuditConnection": "Server=.;Database=AuditDb;Trusted_Connection=true;"
  }
}
```

### Program.cs
```csharp
// Registrar DbContexts
builder.Services.AddDbContext<LibraryContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LibraryConnection")));

builder.Services.AddDbContext<BookstoreContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("BookstoreConnection")));

builder.Services.AddDbContext<AuditContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AuditConnection")));

// Registrar Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Registrar Serviços de Aplicação
builder.Services.AddScoped<BookApplicationService>();
builder.Services.AddScoped<AuthorApplicationService>();
builder.Services.AddScoped<ProductApplicationService>();
builder.Services.AddScoped<StoreApplicationService>();
```

## 📡 API - Endpoints

### 🔖 Livros (Banco 1)
```
POST   /api/books                      - Criar livro
GET    /api/books                      - Listar todos
GET    /api/books/{id}                 - Obter um livro
PUT    /api/books/{id}                 - Atualizar livro
DELETE /api/books/{id}                 - Deletar livro
POST   /api/books/{id}/authors         - Adicionar autor
DELETE /api/books/{id}/authors/{authorId} - Remover autor
```

### ✍️ Autores (Banco 1)
```
POST   /api/authors      - Criar autor
GET    /api/authors      - Listar todos
GET    /api/authors/{id} - Obter um autor
PUT    /api/authors/{id} - Atualizar autor
DELETE /api/authors/{id} - Deletar autor
```

### 📦 Produtos (Banco 2)
```
POST   /api/products                          - Criar produto
GET    /api/products                          - Listar todos
GET    /api/products/{id}                     - Obter um produto
PUT    /api/products/{id}                     - Atualizar produto
DELETE /api/products/{id}                     - Deletar produto
POST   /api/products/{id}/stores              - Adicionar a loja
PUT    /api/products/{id}/stores/{storeId}/stock - Atualizar estoque
DELETE /api/products/{id}/stores/{storeId}   - Remover de loja
```

### 🏪 Lojas (Banco 2)
```
POST   /api/stores      - Criar loja
GET    /api/stores      - Listar todas
GET    /api/stores/{id} - Obter uma loja
PUT    /api/stores/{id} - Atualizar loja
DELETE /api/stores/{id} - Deletar loja
```

## 💡 Exemplos de Uso

### 1. Criar um Livro com Autores

```bash
# Criar o livro
curl -X POST http://localhost:5000/api/books \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Clean Code",
    "isbn": "978-0132350884",
    "description": "A Handbook of Agile Software Craftsmanship",
    "publicationYear": 2008,
    "pages": 464
  }'
# Retorna: { "id": 1, "title": "Clean Code", ... }

# Criar autor
curl -X POST http://localhost:5000/api/authors \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Robert C. Martin",
    "birthDate": "1952-12-17",
    "nationality": "American"
  }'
# Retorna: { "id": 1, "name": "Robert C. Martin", ... }

# Associar autor ao livro
curl -X POST http://localhost:5000/api/books/1/authors \
  -H "Content-Type: application/json" \
  -d '{
    "authorId": 1,
    "authorOrder": 1
  }'

# Obter livro com autores
curl http://localhost:5000/api/books/1
# Retorna: {
#   "id": 1,
#   "title": "Clean Code",
#   "authors": [
#     { "authorId": 1, "authorName": "Robert C. Martin", "authorOrder": 1 }
#   ]
# }
```

### 2. Criar Produto e Adicionar a Lojas

```bash
# Criar produto
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Clean Code",
    "isbn": "978-0132350884",
    "price": 45.99
  }'

# Criar loja
curl -X POST http://localhost:5000/api/stores \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Livraria Central",
    "address": "Rua A, 123",
    "city": "São Paulo"
  }'

# Adicionar produto à loja com quantidade em estoque
curl -X POST http://localhost:5000/api/products/1/stores \
  -H "Content-Type: application/json" \
  -d '{
    "storeId": 1,
    "stockQuantity": 50
  }'

# Atualizar estoque
curl -X PUT http://localhost:5000/api/products/1/stores/1/stock \
  -H "Content-Type: application/json" \
  -d '{ "newQuantity": 40 }'
```

## 🎓 O Que Você Aprende

1. ✅ Múltiplos DbContexts com Entity Framework Core
2. ✅ Relacionamentos N:N com mapeamento explícito
3. ✅ Padrão Unit of Work para orquestrar múltiplos bancos
4. ✅ Padrão Repository genérico
5. ✅ Padrão Service para lógica de negócio
6. ✅ DTOs para desacoplamento
7. ✅ Separação em camadas DDD
8. ✅ Transações assíncronas
9. ✅ Injeção de dependência
10. ✅ Validações de negócio

## 📝 Estrutura de Código Comentado

Todo o código está **extensamente comentado** com explicações educativas:

- **Comentários XML** para documentação de classes/métodos
- **Comentários inline** explicando a lógica
- **Resumos explicando conceitos** como padrões e boas práticas

## 🚀 Como Executar

1. **Clone o repositório**
   ```bash
   git clone <url>
   cd MyManyDbs
   ```

2. **Configure as strings de conexão** em `appsettings.json`

3. **Crie as migrações e bancos**
   ```bash
   dotnet ef migrations add InitialCreate --project MyManyDbs.Infra --startup-project MyManyDbs.API
   dotnet ef database update --project MyManyDbs.Infra --startup-project MyManyDbs.API
   ```

4. **Execute a API**
   ```bash
   dotnet run --project MyManyDbs.API
   ```

5. **Teste os endpoints** usando Swagger em `https://localhost:5001/swagger`

## 📚 Recursos Adicionais

- [Entity Framework Core Documentation](https://learn.microsoft.com/en-us/ef/core/)
- [Unit of Work Pattern](https://martinfowler.com/eaaCatalog/unitOfWork.html)
- [Repository Pattern](https://martinfowler.com/eaaCatalog/repository.html)
- [Domain-Driven Design](https://en.wikipedia.org/wiki/Domain-driven_design)

## 📄 Licença

Projeto educativo - Livre para usar e modificar.

---

**Desenvolvido com ❤️ para fins educacionais**
