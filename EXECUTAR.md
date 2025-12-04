# 🚀 Guia de Execução - MyManyDbs

Um guia passo-a-passo para configurar e executar o projeto educativo de múltiplos bancos de dados.

## 📋 Pré-requisitos

Antes de começar, certifique-se de ter:

- [ ] **.NET 9 SDK** - [Download](https://dotnet.microsoft.com/download)
- [ ] **SQL Server** ou **SQL Server LocalDB** - Incluso com Visual Studio
- [ ] **Visual Studio Code** ou **Visual Studio 2022+**
- [ ] **Entity Framework Core CLI**

```bash
# Instalar EF Core CLI (se ainda não tiver)
dotnet tool install --global dotnet-ef
```

## 🔧 Passo 1: Configurar Strings de Conexão

Edite o arquivo `MyManyDbs.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "LibraryConnection": "Server=(local);Database=LibraryDb;Trusted_Connection=true;Encrypt=false;",
    "BookstoreConnection": "Server=(local);Database=BookstoreDb;Trusted_Connection=true;Encrypt=false;",
    "AuditConnection": "Server=(local);Database=AuditDb;Trusted_Connection=true;Encrypt=false;"
  }
}
```

**Opções de string de conexão:**

### Para SQL Server LocalDB (Windows)
```
Server=(local);Database=LibraryDb;Trusted_Connection=true;Encrypt=false;
```

### Para SQL Server em Machine Específica
```
Server=MEUCOMPUTER\SQLEXPRESS;Database=LibraryDb;Trusted_Connection=true;Encrypt=false;
```

### Com Autenticação (Usuário e Senha)
```
Server=localhost;Database=LibraryDb;User Id=sa;Password=Sua@Senha123!;Encrypt=false;
```

## 📦 Passo 2: Restaurar Dependências

```bash
# Ir para a raiz do projeto
cd MyManyDbs

# Restaurar todos os pacotes NuGet
dotnet restore
```

## 🏗️ Passo 3: Criar as Migrações

Execute os comandos na ordem abaixo a partir da **raiz da solução**:

### 3.1 Criar Migration do Library Context

```bash
dotnet ef migrations add InitialCreate \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext \
  -o Data/Migrations/Library
```

### 3.2 Criar Migration do Bookstore Context

```bash
dotnet ef migrations add InitialCreate \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context BookstoreContext \
  -o Data/Migrations/Bookstore
```

### 3.3 Criar Migration do Audit Context

```bash
dotnet ef migrations add InitialCreate \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context AuditContext \
  -o Data/Migrations/Audit
```

**Resultado esperado:**
```
✓ Added migration 'InitialCreate' to project 'MyManyDbs.Infra'.
```

## 🗄️ Passo 4: Criar os Bancos de Dados

Execute os comandos na ordem abaixo:

### 4.1 Atualizar Library Database

```bash
dotnet ef database update \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext
```

**Saída esperada:**
```
Build started...
Build succeeded.
Applying migration '20240101120000_InitialCreate'.
Done.
```

### 4.2 Atualizar Bookstore Database

```bash
dotnet ef database update \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context BookstoreContext
```

### 4.3 Atualizar Audit Database

```bash
dotnet ef database update \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context AuditContext
```

✅ **Todos os 3 bancos foram criados!**

## 🔍 Passo 5: Verificar os Bancos (Opcional)

Abra o **SQL Server Management Studio** e verifique:

### Library Database
```sql
USE LibraryDb;
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES;
-- Esperado: Books, Authors, BookAuthors, __EFMigrationsHistory
```

### Bookstore Database
```sql
USE BookstoreDb;
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES;
-- Esperado: Products, Stores, ProductStores, __EFMigrationsHistory
```

### Audit Database
```sql
USE AuditDb;
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES;
-- Esperado: AuditLogs, __EFMigrationsHistory
```

## 🚀 Passo 6: Executar a API

### Via Terminal

```bash
# A partir da raiz do projeto
dotnet run --project MyManyDbs.API
```

**Saída esperada:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to exit.
```

### Via Visual Studio

1. Clique em `MyManyDbs.API` como projeto de inicialização
2. Pressione `F5` ou clique em "Run"

### Via Visual Studio Code

```bash
# Instalar extensão C# da Microsoft (se ainda não tiver)
# Pressione F5 ou vá em Run → Start Debugging
```

## 🧪 Passo 7: Testar os Endpoints

A API estará disponível em: `https://localhost:5001`

### Swagger UI (Recomendado)

Acesse em seu navegador:
```
https://localhost:5001/swagger/index.html
```

Ou para OpenAPI 3.0:
```
https://localhost:5001/openapi/v1.json
```

### Via cURL

```bash
# Listar todos os livros (deve retornar array vazio [])
curl https://localhost:5001/api/books

# Criar um livro
curl -X POST https://localhost:5001/api/books \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Clean Code",
    "isbn": "978-0132350884",
    "description": "A Handbook of Agile Software Craftsmanship",
    "publicationYear": 2008,
    "pages": 464
  }'

# Criar um autor
curl -X POST https://localhost:5001/api/authors \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Robert C. Martin",
    "birthDate": "1952-12-17",
    "nationality": "American"
  }'

# Associar autor ao livro
curl -X POST https://localhost:5001/api/books/1/authors \
  -H "Content-Type: application/json" \
  -d '{
    "authorId": 1,
    "authorOrder": 1
  }'

# Obter o livro com autores
curl https://localhost:5001/api/books/1
```

### Via Postman

1. Importe a coleção de endpoints (veja arquivo `postman_collection.json`)
2. Configure as variáveis de ambiente se necessário
3. Execute as requisições na ordem

## 📚 Documentação

Após iniciar a API, acesse:

- **Swagger UI:** `https://localhost:5001/swagger`
- **README Principal:** `./README.md`
- **Padrões e Conceitos:** `./PADROES_E_CONCEITOS.md`
- **Guia de Migrações:** `./MIGRATIONS_GUIDE.md`

## 🆘 Troubleshooting

### Erro: "Cannot connect to database"

**Solução:**
1. Verifique se SQL Server está rodando
2. Confirme a string de conexão em `appsettings.json`
3. Verifique permissões do usuário Windows

```bash
# Testar conexão SQL Server
sqlcmd -S (local) -E
```

### Erro: "The project either does not contain an implementation of IDesignTimeDbContextFactory"

**Solução:**
- Certifique-se de usar `--startup-project MyManyDbs.API` nos comandos ef

### Erro: "Migration already exists"

**Solução:**
```bash
# Remover a migration anterior
dotnet ef migrations remove \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context LibraryContext

# Criar novamente
dotnet ef migrations add InitialCreate ...
```

### Erro: "Pending model changes"

**Solução:**
```bash
# Criar nova migration para as mudanças pendentes
dotnet ef migrations add [NomeMigration] \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context [NomeContext]

# Aplicar
dotnet ef database update ...
```

### API inicia mas endpoints retornam 404

**Solução:**
1. Verifique se a URL está correta (inclua `/api/`)
2. Verifique se `MapControllers()` está em `Program.cs`
3. Revise se os controladores têm o atributo `[ApiController]` e `[Route]`

## 📝 Rotina de Desenvolvimento

Cada vez que modificar entidades ou configurações:

```bash
# 1. Criar migration
dotnet ef migrations add [DescricaoDaMudanca] \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context [NomeContext] \
  -o Data/Migrations/[Pasta]

# 2. Aplicar ao banco
dotnet ef database update \
  --project MyManyDbs.Infra \
  --startup-project MyManyDbs.API \
  --context [NomeContext]

# 3. Testar na API
dotnet run --project MyManyDbs.API
```

## 🎯 Próximos Passos

1. ✅ Explorar os endpoints via Swagger
2. ✅ Criar dados de teste
3. ✅ Estudar o código comentado nos serviços
4. ✅ Ler `PADROES_E_CONCEITOS.md` para entender o design
5. ✅ Modificar as entidades e criar novas migrations
6. ✅ Implementar novos endpoints CRUD

## 💡 Dicas

- Use `https://localhost:5001/swagger` para documentação interativa
- Todo arquivo tem comentários XML explicando cada seção
- O código está organizado por camadas (API → Application → Domain → Infra)
- Cada repositório, serviço e controlador é educativo e bem comentado

## ✅ Checklist de Sucesso

- [ ] .NET 9 SDK instalado e funcionando
- [ ] SQL Server disponível
- [ ] Strings de conexão configuradas
- [ ] Dependências restauradas (`dotnet restore`)
- [ ] 3 migrations criadas (Library, Bookstore, Audit)
- [ ] 3 bancos de dados criados
- [ ] API inicia sem erros
- [ ] Swagger acessível em `https://localhost:5001/swagger`
- [ ] Endpoints retornam respostas HTTP 200+
- [ ] Dados são salvos nos bancos de dados corretos

---

**Parabéns! Você tem um projeto completo de múltiplos bancos de dados rodando!** 🎉

Para dúvidas, consulte a documentação nos arquivos `.md` do projeto.
