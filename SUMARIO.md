# 📑 Sumário do Projeto MyManyDbs

## 🎯 Visão Geral

Um projeto educativo em **ASP.NET Core 9** que demonstra a integração de **3 bancos de dados diferentes** usando Entity Framework Core com o padrão **Unit of Work** e **Repository**.

**Domínio:** Sistema de Biblioteca + Livraria + Auditoria
**Linguagem:** C# com comentários educativos extensivos
**Padrões:** DDD em Camadas, Unit of Work, Repository, DTO

---

## 📂 Estrutura de Arquivos

```
MyManyDbs/
├── 📄 README.md                     ← Guia principal do projeto
├── 📄 EXECUTAR.md                   ← Passo-a-passo para rodar
├── 📄 MIGRATIONS_GUIDE.md           ← Guia de criação de migrations
├── 📄 PADROES_E_CONCEITOS.md        ← Explicação de padrões
├── 📄 .gitignore                    ← Arquivos a ignorar no Git
├── 📄 .editorconfig                 ← Formatação de código
├── 📄 MyManyDbs.sln                 ← Solução principal
├── 🔧 setup.sh                      ← Script de setup automático
│
├── 📁 MyManyDbs.API/                ← Camada de Apresentação (HTTP)
│   ├── Program.cs                   ← Configuração DI e DbContexts
│   ├── appsettings.json             ← Configuração de ambiente
│   ├── appsettings.Local.json       ← Strings de conexão
│   ├── MyManyDbs.API.http           ← Testes HTTP interativos
│   ├── 📁 Controllers/              ← Controladores REST
│   │   ├── BooksController.cs       ← CRUD de Livros + relacionamento N:N
│   │   ├── AuthorsController.cs     ← CRUD de Autores
│   │   ├── ProductsController.cs    ← CRUD de Produtos + relacionamento N:N
│   │   └── StoresController.cs      ← CRUD de Lojas
│   └── 📁 Properties/
│       └── launchSettings.json      ← Configuração de launch
│
├── 📁 MyManyDbs.Domain/             ← Camada de Domínio (Entidades)
│   └── 📁 Entities/
│       ├── Author.cs                ← Entidade: Autor
│       ├── Book.cs                  ← Entidade: Livro
│       ├── BookAuthor.cs            ← Mapeamento N:N (Livro-Autor)
│       ├── Product.cs               ← Entidade: Produto
│       ├── Store.cs                 ← Entidade: Loja
│       ├── ProductStore.cs          ← Mapeamento N:N (Produto-Loja)
│       └── AuditLog.cs              ← Entidade: Log de Auditoria
│
├── 📁 MyManyDbs.Application/        ← Camada de Aplicação (Lógica de Negócio)
│   └── 📁 Services/
│       ├── BookApplicationService.cs     ← Serviço para Livros
│       ├── AuthorApplicationService.cs   ← Serviço para Autores
│       ├── ProductApplicationService.cs  ← Serviço para Produtos
│       └── StoreApplicationService.cs    ← Serviço para Lojas
│
├── 📁 MyManyDbs.Communication/      ← DTOs (Transfer Objects)
│   └── 📁 DTOs/
│       ├── AuthorDTO.cs             ← DTOs para Autor
│       ├── BookDTO.cs               ← DTOs para Livro e relacionamento
│       ├── ProductDTO.cs            ← DTOs para Produto e relacionamento
│       └── StoreDTO.cs              ← DTOs para Loja e relacionamento
│
├── 📁 MyManyDbs.Infra/              ← Camada de Infraestrutura (Dados)
│   └── 📁 Data/
│       ├── 📁 Contexts/
│       │   ├── LibraryContext.cs    ← DbContext 1: Biblioteca (Livros, Autores)
│       │   ├── BookstoreContext.cs  ← DbContext 2: Livraria (Produtos, Lojas)
│       │   └── AuditContext.cs      ← DbContext 3: Auditoria (Logs)
│       └── 📁 UnitOfWork/
│           ├── IUnitOfWork.cs       ← Interface do padrão Unit of Work
│           ├── IRepository.cs       ← Interface genérica de Repository
│           ├── Repository.cs        ← Implementação genérica de Repository
│           └── UnitOfWork.cs        ← Implementação do Unit of Work (coordena 3 contextos)
│
└── 📁 MyManyDbs.Exceptions/         ← Exceções customizadas (para futuro)
    └── Class1.cs                    ← Placeholder
```

---

## 🏗️ Arquitetura em Camadas

```
┌─────────────────────────────────────────────┐
│  API (Controllers)                          │
│  - Recebe requisições HTTP                  │
│  - Retorna JSON                             │
│  - Valida entrada básica                    │
└────────────┬────────────────────────────────┘
             │ usa via DI
┌────────────▼────────────────────────────────┐
│  Application (Services)                     │
│  - Lógica de negócio                        │
│  - Orquestra repositórios                   │
│  - Converte DTOs ↔ Entidades                │
│  - Validações de regras                     │
└────────────┬────────────────────────────────┘
             │ usa
┌────────────▼────────────────────────────────┐
│  Domain (Entities)                          │
│  - Book, Author, Product, Store             │
│  - BookAuthor (N:N mapeamento)              │
│  - ProductStore (N:N mapeamento)            │
│  - AuditLog                                 │
└────────────┬────────────────────────────────┘
             │ persistem em
┌────────────▼────────────────────────────────┐
│  Infrastructure (DbContexts + Repository)   │
│  - LibraryContext (DB 1)                    │
│  - BookstoreContext (DB 2)                  │
│  - AuditContext (DB 3)                      │
│  - Unit of Work (coordena 3 contextos)      │
│  - Repository<T> (CRUD genérico)            │
└─────────────────────────────────────────────┘
```

---

## 🗄️ 3 Bancos de Dados

### 📚 Database 1: LibraryDb (Biblioteca)

Gerencia livros e autores com relacionamento N:N explícito.

```sql
-- Tabela: Books
CREATE TABLE Books (
    Id INT PRIMARY KEY IDENTITY,
    Title NVARCHAR(255) NOT NULL,
    ISBN NVARCHAR(20) UNIQUE NOT NULL,
    Description NVARCHAR(1000),
    PublicationYear INT,
    Pages INT,
    CreatedAt DATETIME DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME NULL
);

-- Tabela: Authors
CREATE TABLE Authors (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(255) NOT NULL,
    BirthDate DATETIME,
    Nationality NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME NULL
);

-- Tabela de Mapeamento N:N com dados adicionais
CREATE TABLE BookAuthors (
    Id INT PRIMARY KEY IDENTITY,
    BookId INT NOT NULL,
    AuthorId INT NOT NULL,
    AuthorOrder INT,  -- ← Dado adicional armazenado
    CreatedAt DATETIME DEFAULT GETUTCDATE(),
    FOREIGN KEY (BookId) REFERENCES Books(Id) ON DELETE CASCADE,
    FOREIGN KEY (AuthorId) REFERENCES Authors(Id) ON DELETE CASCADE,
    UNIQUE(BookId, AuthorId)
);
```

### 🏪 Database 2: BookstoreDb (Livraria)

Gerencia produtos (livros à venda) e lojas com relacionamento N:N.

```sql
-- Tabela: Products
CREATE TABLE Products (
    Id INT PRIMARY KEY IDENTITY,
    Title NVARCHAR(255) NOT NULL,
    ISBN NVARCHAR(20) NOT NULL,
    Price DECIMAL(18,2),
    CreatedAt DATETIME DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME NULL
);

-- Tabela: Stores
CREATE TABLE Stores (
    Id INT PRIMARY KEY IDENTITY,
    Name NVARCHAR(255) NOT NULL,
    Address NVARCHAR(500) NOT NULL,
    City NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME NULL
);

-- Tabela de Mapeamento N:N com estoque
CREATE TABLE ProductStores (
    Id INT PRIMARY KEY IDENTITY,
    ProductId INT NOT NULL,
    StoreId INT NOT NULL,
    StockQuantity INT,  -- ← Dado adicional armazenado
    AddedToStoreAt DATETIME DEFAULT GETUTCDATE(),
    LastStockUpdateAt DATETIME NULL,
    FOREIGN KEY (ProductId) REFERENCES Products(Id) ON DELETE CASCADE,
    FOREIGN KEY (StoreId) REFERENCES Stores(Id) ON DELETE CASCADE,
    UNIQUE(ProductId, StoreId)
);
```

### 📋 Database 3: AuditDb (Auditoria)

Registra todas as operações dos outros bancos.

```sql
-- Tabela: AuditLogs
CREATE TABLE AuditLogs (
    Id INT PRIMARY KEY IDENTITY,
    EntityName NVARCHAR(100) NOT NULL,
    EntityId INT,
    OperationType NVARCHAR(20),  -- Create, Update, Delete
    OldValues NVARCHAR(MAX),     -- JSON
    NewValues NVARCHAR(MAX),     -- JSON
    Database NVARCHAR(50),       -- Library, Bookstore, Audit
    Timestamp DATETIME DEFAULT GETUTCDATE(),
    UserId NVARCHAR(100) NULL
);
```

---

## 🔌 Endpoints da API

### 📖 Livros (Bank 1)
```
POST   /api/books                      Criar livro
GET    /api/books                      Listar todos
GET    /api/books/{id}                 Obter um livro
PUT    /api/books/{id}                 Atualizar livro
DELETE /api/books/{id}                 Deletar livro
POST   /api/books/{id}/authors         Adicionar autor
DELETE /api/books/{id}/authors/{authorId} Remover autor
```

### ✍️ Autores (Bank 1)
```
POST   /api/authors      Criar autor
GET    /api/authors      Listar todos
GET    /api/authors/{id} Obter um autor
PUT    /api/authors/{id} Atualizar autor
DELETE /api/authors/{id} Deletar autor
```

### 📦 Produtos (Bank 2)
```
POST   /api/products                          Criar produto
GET    /api/products                          Listar todos
GET    /api/products/{id}                     Obter um produto
PUT    /api/products/{id}                     Atualizar produto
DELETE /api/products/{id}                     Deletar produto
POST   /api/products/{id}/stores              Adicionar a loja
PUT    /api/products/{id}/stores/{storeId}/stock Atualizar estoque
DELETE /api/products/{id}/stores/{storeId}   Remover de loja
```

### 🏬 Lojas (Bank 2)
```
POST   /api/stores      Criar loja
GET    /api/stores      Listar todas
GET    /api/stores/{id} Obter uma loja
PUT    /api/stores/{id} Atualizar loja
DELETE /api/stores/{id} Deletar loja
```

---

## 🎓 Conceitos Educativos

### 1. **Unit of Work Pattern**
Coordena múltiplos repositórios em uma transação única.
- Local: `MyManyDbs.Infra/Data/UnitOfWork/UnitOfWork.cs`

### 2. **Repository Pattern**
Encapsula lógica de acesso a dados.
- Local: `MyManyDbs.Infra/Data/UnitOfWork/Repository.cs`

### 3. **N:N Relationships (Explicit Mapping)**
Mapeamento explícito de relacionamentos com dados adicionais.
- BookAuthor: Armazena `AuthorOrder`
- ProductStore: Armazena `StockQuantity` e datas

### 4. **Data Transfer Objects (DTOs)**
Desacoplam API da estrutura de domínio.
- Local: `MyManyDbs.Communication/DTOs/`

### 5. **Dependency Injection**
Configurado em `Program.cs` para injetar serviços automaticamente.

### 6. **Domain-Driven Design (DDD)**
Código organizado em camadas com responsabilidades claras.

### 7. **Async/Await**
Todas as operações de I/O são assíncronas.

### 8. **Multiple DbContexts**
Cada banco de dados tem seu próprio contexto.

---

## 📝 Fluxo de uma Requisição

```
Cliente HTTP
    ↓ POST /api/books
┌───────────────────────────────────┐
│ BooksController.CreateBook()       │ ← Camada API
│ - Valida entrada                  │
│ - Chama serviço                   │
└────────────┬──────────────────────┘
             ↓
┌───────────────────────────────────┐
│ BookApplicationService            │ ← Camada Application
│ - Validações de negócio           │
│ - Chamadas ao repositório         │
│ - Converte DTO → Entidade         │
└────────────┬──────────────────────┘
             ↓
┌───────────────────────────────────┐
│ IUnitOfWork.Books.Add()           │ ← Camada Infra
│ - Adiciona em memória             │
└────────────┬──────────────────────┘
             ↓
┌───────────────────────────────────┐
│ UnitOfWork.SaveChangesAsync()     │ ← Camada Infra
│ - LibraryContext.SaveChangesAsync │
│ - Persiste no BD1                 │
└────────────┬──────────────────────┘
             ↓
┌───────────────────────────────────┐
│ LibraryDb (SQL Server)            │ ← Banco de Dados
│ - INSERT INTO Books ...           │
└──────────────────────────────────┘
```

---

## 💻 Comandos Principais

### Setup Inicial
```bash
# Restaurar dependências
dotnet restore

# Criar migrações para os 3 contextos
dotnet ef migrations add InitialCreate --project MyManyDbs.Infra --startup-project MyManyDbs.API --context LibraryContext -o Data/Migrations/Library
dotnet ef migrations add InitialCreate --project MyManyDbs.Infra --startup-project MyManyDbs.API --context BookstoreContext -o Data/Migrations/Bookstore
dotnet ef migrations add InitialCreate --project MyManyDbs.Infra --startup-project MyManyDbs.API --context AuditContext -o Data/Migrations/Audit

# Aplicar migrações para criar bancos
dotnet ef database update --project MyManyDbs.Infra --startup-project MyManyDbs.API --context LibraryContext
dotnet ef database update --project MyManyDbs.Infra --startup-project MyManyDbs.API --context BookstoreContext
dotnet ef database update --project MyManyDbs.Infra --startup-project MyManyDbs.API --context AuditContext

# Executar API
dotnet run --project MyManyDbs.API
```

### Desenvolvimento
```bash
# Após modificar entidades, criar nova migration
dotnet ef migrations add [NomeMigration] --project MyManyDbs.Infra --startup-project MyManyDbs.API --context [NomeContext] -o Data/Migrations/[Pasta]

# Aplicar migration
dotnet ef database update --project MyManyDbs.Infra --startup-project MyManyDbs.API --context [NomeContext]

# Ver migrações aplicadas
dotnet ef migrations list --project MyManyDbs.Infra --startup-project MyManyDbs.API --context [NomeContext]
```

---

## 📚 Arquivos de Documentação

| Arquivo | Descrição |
|---------|-----------|
| `README.md` | Visão geral e exemplos de uso |
| `EXECUTAR.md` | Passo-a-passo completo para rodar |
| `MIGRATIONS_GUIDE.md` | Guia detalhado de migrações EF |
| `PADROES_E_CONCEITOS.md` | Explicação de padrões de design |

---

## ✨ Características Principais

✅ 3 bancos de dados integrados  
✅ Relacionamentos N:N com mapeamento explícito  
✅ Unit of Work para transações múltiplas  
✅ Repository genérico reutilizável  
✅ Serviços de aplicação com lógica de negócio  
✅ DTOs para desacoplamento  
✅ Arquitetura DDD em camadas  
✅ Operações assíncronas  
✅ Injeção de dependência  
✅ **Código extensamente comentado para fins educativos**

---

## 🎯 Próximos Passos para Aprender

1. ✅ Leia `README.md` para visão geral
2. ✅ Siga `EXECUTAR.md` para configurar
3. ✅ Explore os endpoints via Swagger
4. ✅ Estude `PADROES_E_CONCEITOS.md`
5. ✅ Leia o código comentado nos serviços
6. ✅ Crie novas entidades e endpoints
7. ✅ Estude as migrations em `MIGRATIONS_GUIDE.md`

---

**Desenvolvido com ❤️ para fins educacionais** 📚
