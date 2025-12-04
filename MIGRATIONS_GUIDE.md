# Guia Completo: Criando Migrações e Bancos de Dados

Este guia explica como criar as migrações e os bancos de dados para os 3 contextos.

## 📋 Pré-requisitos

- .NET 9 SDK instalado
- SQL Server LocalDB instalado (ou outro banco de dados)
- Entity Framework Core CLI instalado

```bash
dotnet tool install --global dotnet-ef
```

## 🗂️ Estrutura de Pastas de Migrações

Vamos criar pastas separadas para cada contexto:

```
MyManyDbs.Infra/
├── Data/
│   ├── Contexts/
│   │   ├── LibraryContext.cs
│   │   ├── BookstoreContext.cs
│   │   └── AuditContext.cs
│   ├── Migrations/
│   │   ├── Library/
│   │   │   ├── 20231201120000_InitialCreate.cs
│   │   │   ├── 20231201120000_InitialCreate.Designer.cs
│   │   │   └── LibraryContextModelSnapshot.cs
│   │   ├── Bookstore/
│   │   │   ├── 20231201120100_InitialCreate.cs
│   │   │   ├── 20231201120100_InitialCreate.Designer.cs
│   │   │   └── BookstoreContextModelSnapshot.cs
│   │   └── Audit/
│   │       ├── 20231201120200_InitialCreate.cs
│   │       ├── 20231201120200_InitialCreate.Designer.cs
│   │       └── AuditContextModelSnapshot.cs
│   └── UnitOfWork/
│       ├── IUnitOfWork.cs
│       ├── IRepository.cs
│       ├── Repository.cs
│       └── UnitOfWork.cs
```

## 🔧 Configuração do Projeto

### 1. Editar MyManyDbs.Infra.csproj

Certifique-se de que o arquivo `.csproj` contém as dependências corretas:

```xml
<ItemGroup>
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.0" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.0">
        <PrivateAssets>all</PrivateAssets>
        <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
</ItemGroup>
```

## 📝 Criando as Migrações

Execute os comandos abaixo a partir da **raiz da solução**:

### Passo 1: Criar Migrações do Library Context

```bash
# Criar pasta de migrações
mkdir -p MyManyDbs.Infra/Data/Migrations/Library

# Criar a migration
dotnet ef migrations add InitialCreate \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext \
  -o Data/Migrations/Library
```

**O que acontece:**
- ✅ Cria `20230101120000_InitialCreate.cs` (migration)
- ✅ Cria `20230101120000_InitialCreate.Designer.cs` (metadata)
- ✅ Atualiza `LibraryContextModelSnapshot.cs` (snapshot)

### Passo 2: Criar Migrações do Bookstore Context

```bash
# Criar pasta de migrações
mkdir -p MyManyDbs.Infra/Data/Migrations/Bookstore

# Criar a migration
dotnet ef migrations add InitialCreate \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context BookstoreContext \
  -o Data/Migrations/Bookstore
```

### Passo 3: Criar Migrações do Audit Context

```bash
# Criar pasta de migrações
mkdir -p MyManyDbs.Infra/Data/Migrations/Audit

# Criar a migration
dotnet ef migrations add InitialCreate \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context AuditContext \
  -o Data/Migrations/Audit
```

## 🚀 Aplicando as Migrações

Depois de criar as migrações, aplique-as aos bancos de dados:

### Atualizar Library Database

```bash
dotnet ef database update \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext
```

**O que acontece:**
- ✅ Cria banco de dados `LibraryDb` (ou o nome configurado)
- ✅ Cria tabelas: `Books`, `Authors`, `BookAuthors`
- ✅ Cria índices e constraints

### Atualizar Bookstore Database

```bash
dotnet ef database update \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context BookstoreContext
```

**O que acontece:**
- ✅ Cria banco de dados `BookstoreDb`
- ✅ Cria tabelas: `Products`, `Stores`, `ProductStores`
- ✅ Cria índices e constraints

### Atualizar Audit Database

```bash
dotnet ef database update \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context AuditContext
```

**O que acontece:**
- ✅ Cria banco de dados `AuditDb`
- ✅ Cria tabela: `AuditLogs`
- ✅ Cria índices

## 📊 Verificando os Bancos

### Via SQL Server Management Studio

```sql
-- Verificar tabelas do LibraryDb
USE LibraryDb;
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE';

-- Saída esperada:
-- Books
-- Authors
-- BookAuthors
-- __EFMigrationsHistory
```

### Via SQL Query

```sql
-- Contar registros
SELECT 'Books' as [Table], COUNT(*) as [Count] FROM Books
UNION ALL
SELECT 'Authors', COUNT(*) FROM Authors
UNION ALL
SELECT 'BookAuthors', COUNT(*) FROM BookAuthors;
```

## 🔄 Fazendo Mudanças no Modelo

### 1. Adicionar nova propriedade à entidade

```csharp
// MyManyDbs.Domain/Entities/Book.cs
public class Book
{
    // ... propriedades existentes ...
    
    public string Publisher { get; set; } = string.Empty;  // Nova!
}
```

### 2. Atualizar configuração no DbContext

```csharp
// MyManyDbs.Infra/Data/Contexts/LibraryContext.cs
modelBuilder.Entity<Book>(entity =>
{
    // ... configurações existentes ...
    
    entity.Property(b => b.Publisher)
        .HasMaxLength(255)
        .HasComment("Editora do livro");
});
```

### 3. Criar nova migration

```bash
dotnet ef migrations add AddPublisherToBook \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext \
  -o Data/Migrations/Library
```

### 4. Aplicar migration

```bash
dotnet ef database update \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext
```

## 🔍 Comandos Úteis

### Ver histórico de migrações

```bash
dotnet ef migrations list \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext
```

**Saída:**
```
20231201120000_InitialCreate
```

### Reverter última migration (ainda não aplicada)

```bash
dotnet ef migrations remove \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext
```

### Reverter para migration anterior (já aplicada)

```bash
# Reverter para a migration anterior
dotnet ef database update 20231201110000 \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext

# Ou reverter tudo (cuidado!)
dotnet ef database update 0 \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext
```

### Ver SQL gerado

```bash
dotnet ef migrations script \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext
```

### Gerar script SQL para produção

```bash
dotnet ef migrations script \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext \
  --output migrations.sql \
  --idempotent
```

O arquivo `migrations.sql` pode ser executado manualmente no banco de produção.

## ⚠️ Troubleshooting

### Erro: "The project either does not contain an implementation of IDesignTimeDbContextFactory..."

**Solução:** Certifique-se de que tem um `Program.cs` correto no projeto de startup.

### Erro: "Cannot use DbContextOptionsBuilder to create a DbContext..."

**Solução:** Use `--startup-project MyManyDbs.API` para indicar qual projeto tem o `Program.cs`.

### Erro: "The connection string 'DefaultConnection' was not found..."

**Solução:** Configure as strings de conexão em `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "LibraryConnection": "Server=(local);Database=LibraryDb;Trusted_Connection=true;Encrypt=false;",
    "BookstoreConnection": "Server=(local);Database=BookstoreDb;Trusted_Connection=true;Encrypt=false;",
    "AuditConnection": "Server=(local);Database=AuditDb;Trusted_Connection=true;Encrypt=false;"
  }
}
```

### Erro: "There are pending model changes..."

**Solução:** Crie uma nova migration:

```bash
dotnet ef migrations add [NomeMigration] \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context [NomeContext]
```

## 📚 Recursos Adicionais

- [Entity Framework Core Migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations)
- [Configuring a DbContext](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration)
- [Database Providers](https://learn.microsoft.com/en-us/ef/core/providers)

## ✅ Checklist Final

- [ ] Migrações criadas para os 3 contextos
- [ ] Bancos de dados criados com `database update`
- [ ] Tabelas visíveis em SQL Server Management Studio
- [ ] Índices e constraints criados corretamente
- [ ] `__EFMigrationsHistory` preenchida corretamente
- [ ] API pode ser iniciada sem erros
- [ ] Endpoints funcionam e retornam dados do banco

---

**Pronto! Seus 3 bancos estão configurados e prontos para uso!** 🎉
