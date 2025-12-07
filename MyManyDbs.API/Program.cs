using Microsoft.EntityFrameworkCore;
using MyManyDbs.Application.Services;
using MyManyDbs.Infra.Data.Contexts;
using MyManyDbs.Infra.Data.UnitOfWork;

namespace MyManyDbs.API;

/// <summary>
/// CONFIGURAÇÃO DO PROJETO
///
/// Este programa demonstra a integração de 3 bancos de dados diferentes
/// com Entity Framework Core usando o padrão Unit of Work.
///
/// BANCOS DE DADOS:
/// 1. LibraryContext - Banco de Biblioteca (Livros e Autores)
/// 2. BookstoreContext - Banco de Livraria (Produtos e Lojas)
/// 3. AuditContext - Banco de Auditoria (Logs)
///
/// Para fins educativos, todos usam SQLite com arquivos separados.
/// Em produção, você poderia usar SQL Server, PostgreSQL, etc.
/// </summary>
public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ===== CONFIGURAÇÃO DO ENTITY FRAMEWORK CORE =====
        // Registra os 3 DbContexts com suas respectivas strings de conexão

        // DbContext 1: Biblioteca (Livros e Autores)
        builder.Services.AddDbContext<LibraryContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("LibraryConnection")
                    ?? "Data Source=library.db;"
            )
        );

        // DbContext 2: Livraria (Produtos e Lojas)
        builder.Services.AddDbContext<BookstoreContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("BookstoreConnection")
                    ?? "Data Source=bookstore.db;"
            )
        );

        // DbContext 3: Auditoria (Logs)
        builder.Services.AddDbContext<AuditContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("AuditConnection")
                    ?? "Data Source=audit.db;"
            )
        );

        // ===== REGISTRAR UNIT OF WORK =====
        // O Unit of Work é responsável por orquestrar os repositórios dos 3 bancos
        builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

        // ===== REGISTRAR SERVIÇOS DE APLICAÇÃO =====
        // Estes serviços contêm a lógica de negócio e orquestram o Unit of Work

        // Serviços do Banco 1 (Biblioteca)
        builder.Services.AddScoped<BookApplicationService>();
        builder.Services.AddScoped<AuthorApplicationService>();

        // Serviços do Banco 2 (Livraria)
        builder.Services.AddScoped<ProductApplicationService>();
        builder.Services.AddScoped<StoreApplicationService>();

        // ===== CONFIGURAR API =====
        builder.Services.AddControllers();

        // Configurar Swagger/OpenAPI
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        // Habilita Swagger em Development e Local
        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local"))
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "MyManyDbs API v1");
                c.RoutePrefix = string.Empty; // Swagger na raiz (http://localhost:5050/)
            });
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
