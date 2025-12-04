namespace MyManyDbs.Domain.Entities;

/// <summary>
/// Entidade de domínio para Log de Auditoria (Banco 3).
/// Registra todas as operações realizadas no sistema para fins de rastreamento e conformidade.
/// </summary>
public class AuditLog
{
    /// <summary>
    /// Identificador único do log
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nome da entidade que sofreu alteração (ex: "Book", "Author", "Product")
    /// </summary>
    public string EntityName { get; set; } = string.Empty;

    /// <summary>
    /// ID da entidade que sofreu alteração
    /// </summary>
    public int EntityId { get; set; }

    /// <summary>
    /// Tipo de operação realizada: "Create", "Update", "Delete"
    /// </summary>
    public string OperationType { get; set; } = string.Empty;

    /// <summary>
    /// Valores antigos (JSON) - usado apenas em operações de Update e Delete
    /// </summary>
    public string? OldValues { get; set; }

    /// <summary>
    /// Valores novos (JSON) - usado em operações de Create e Update
    /// </summary>
    public string? NewValues { get; set; }

    /// <summary>
    /// Banco de dados em que a operação foi realizada
    /// </summary>
    public string Database { get; set; } = string.Empty;

    /// <summary>
    /// Data e hora da operação
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Usuário que realizou a operação (para futuras implementações de segurança)
    /// </summary>
    public string? UserId { get; set; }
}
