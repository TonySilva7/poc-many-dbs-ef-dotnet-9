using Microsoft.EntityFrameworkCore;
using MyManyDbs.Domain.Entities;

namespace MyManyDbs.Infra.Data.Contexts;

/// <summary>
/// DbContext para o terceiro banco de dados: AUDITORIA
///
/// Este contexto gerencia logs de auditoria.
/// É um banco separado para demonstrar como integrar múltiplos DbContexts
/// e como auditar operações realizadas nos outros bancos.
///
/// VANTAGENS DE BANCO SEPARADO PARA AUDITORIA:
/// - Isolamento: Logs não podem ser excluídos por erro
/// - Escalabilidade: Pode ter policy diferente de retention
/// - Performance: Não afeta buscas nos dados de negócio
/// - Segurança: Pode ter backup/replicação independente
/// </summary>
public class AuditContext : DbContext
{
    /// <summary>
    /// Construtor que recebe as opções de configuração do DbContext.
    /// Este DbContext terá uma string de conexão diferente dos outros.
    /// </summary>
    public AuditContext(DbContextOptions<AuditContext> options)
        : base(options) { }

    /// <summary>
    /// DbSet<T> para logs de auditoria
    /// </summary>
    public DbSet<AuditLog> AuditLogs { get; set; }

    /// <summary>
    /// Método chamado ao criar o modelo (schema) do banco de dados.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== CONFIGURAÇÃO DA ENTIDADE AUDITLOG =====
        modelBuilder.Entity<AuditLog>(entity =>
        {
            // Chave primária
            entity.HasKey(al => al.Id);

            // Propriedades obrigatórias
            entity
                .Property(al => al.EntityName)
                .IsRequired()
                .HasMaxLength(100)
                .HasComment("Nome da entidade alterada (ex: Book, Author)");

            entity
                .Property(al => al.EntityId)
                .HasComment("ID da entidade específica que foi alterada");

            entity
                .Property(al => al.OperationType)
                .IsRequired()
                .HasMaxLength(20) // "Create", "Update", "Delete"
                .HasComment("Tipo de operação: Create, Update ou Delete");

            entity
                .Property(al => al.OldValues)
                .HasColumnType("nvarchar(max)") // Permite textos longos (JSON)
                .HasComment("Valores antigos em formato JSON (para Update/Delete)");

            entity
                .Property(al => al.NewValues)
                .HasColumnType("nvarchar(max)") // Permite textos longos (JSON)
                .HasComment("Valores novos em formato JSON (para Create/Update)");

            entity
                .Property(al => al.Database)
                .IsRequired()
                .HasMaxLength(50)
                .HasComment("Banco de dados onde a operação ocorreu (Library, Bookstore, Audit)");

            entity
                .Property(al => al.Timestamp)
                .HasDefaultValueSql("GETUTCDATE()")
                .HasComment("Data e hora exata da operação");

            entity
                .Property(al => al.UserId)
                .HasMaxLength(100)
                .HasComment("ID do usuário que realizou a operação (opcional)");

            // Índices para buscas eficientes
            // Buscar logs por entidade e tipo
            entity.HasIndex(al => new { al.EntityName, al.OperationType });

            // Buscar logs por data (importante para relatórios)
            entity.HasIndex(al => al.Timestamp);

            // Buscar logs por banco de dados
            entity.HasIndex(al => al.Database);

            // Índice composto para auditoria completa de uma entidade
            entity.HasIndex(al => new
            {
                al.EntityName,
                al.EntityId,
                al.Timestamp,
            });
        });
    }
}
