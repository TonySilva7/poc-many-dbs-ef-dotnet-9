using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyManyDbs.Infra.Data.Migrations.Library
{
    /// <inheritdoc />
    public partial class InitialLibraryMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false,
                        comment: "Nome completo do autor"
                    ),
                    BirthDate = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false,
                        comment: "Data de nascimento"
                    ),
                    Nationality = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false,
                        comment: "País de origem do autor"
                    ),
                    CreatedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false,
                        defaultValueSql: "GETUTCDATE()",
                        comment: "Data de criação do registro"
                    ),
                    UpdatedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: true,
                        comment: "Data da última modificação"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false,
                        comment: "Título do livro"
                    ),
                    ISBN = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: false,
                        comment: "ISBN único do livro"
                    ),
                    Description = table.Column<string>(
                        type: "nvarchar(1000)",
                        maxLength: 1000,
                        nullable: false,
                        comment: "Descrição do conteúdo"
                    ),
                    PublicationYear = table.Column<int>(
                        type: "int",
                        nullable: false,
                        comment: "Ano de publicação"
                    ),
                    Pages = table.Column<int>(
                        type: "int",
                        nullable: false,
                        comment: "Número total de páginas"
                    ),
                    CreatedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false,
                        defaultValueSql: "GETUTCDATE()",
                        comment: "Data de criação do registro"
                    ),
                    UpdatedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: true,
                        comment: "Data da última modificação"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "BookAuthors",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false),
                    AuthorOrder = table.Column<int>(
                        type: "int",
                        nullable: false,
                        comment: "Ordem de aparição do autor no livro (1º, 2º, etc)"
                    ),
                    CreatedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false,
                        defaultValueSql: "GETUTCDATE()",
                        comment: "Data de criação da associação"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookAuthors", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookAuthor_Author",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_BookAuthor_Book",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(name: "IX_Authors_Name", table: "Authors", column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_BookAuthor_Unique",
                table: "BookAuthors",
                columns: new[] { "BookId", "AuthorId" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_BookAuthors_AuthorId",
                table: "BookAuthors",
                column: "AuthorId"
            );

            migrationBuilder.CreateIndex(
                name: "IX_Books_ISBN",
                table: "Books",
                column: "ISBN",
                unique: true
            );

            migrationBuilder.CreateIndex(name: "IX_Books_Title", table: "Books", column: "Title");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "BookAuthors");

            migrationBuilder.DropTable(name: "Authors");

            migrationBuilder.DropTable(name: "Books");
        }
    }
}
