using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyManyDbs.Infra.Data.Migrations.Audit
{
    /// <inheritdoc />
    public partial class InitialAuditMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityName = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false,
                        comment: "Nome da entidade alterada (ex: Book, Author)"
                    ),
                    EntityId = table.Column<int>(
                        type: "int",
                        nullable: false,
                        comment: "ID da entidade específica que foi alterada"
                    ),
                    OperationType = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: false,
                        comment: "Tipo de operação: Create, Update ou Delete"
                    ),
                    OldValues = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true,
                        comment: "Valores antigos em formato JSON (para Update/Delete)"
                    ),
                    NewValues = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: true,
                        comment: "Valores novos em formato JSON (para Create/Update)"
                    ),
                    Database = table.Column<string>(
                        type: "nvarchar(50)",
                        maxLength: 50,
                        nullable: false,
                        comment: "Banco de dados onde a operação ocorreu (Library, Bookstore, Audit)"
                    ),
                    Timestamp = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false,
                        defaultValueSql: "GETUTCDATE()",
                        comment: "Data e hora exata da operação"
                    ),
                    UserId = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: true,
                        comment: "ID do usuário que realizou a operação (opcional)"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Database",
                table: "AuditLogs",
                column: "Database"
            );

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityName_EntityId_Timestamp",
                table: "AuditLogs",
                columns: new[] { "EntityName", "EntityId", "Timestamp" }
            );

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_EntityName_OperationType",
                table: "AuditLogs",
                columns: new[] { "EntityName", "OperationType" }
            );

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_Timestamp",
                table: "AuditLogs",
                column: "Timestamp"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "AuditLogs");
        }
    }
}
