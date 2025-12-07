using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyManyDbs.Infra.Data.Migrations.Bookstore
{
    /// <inheritdoc />
    public partial class InitialBookstoreMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false,
                        comment: "Título do livro sendo vendido"
                    ),
                    ISBN = table.Column<string>(
                        type: "nvarchar(20)",
                        maxLength: 20,
                        nullable: false,
                        comment: "ISBN único do livro"
                    ),
                    Price = table.Column<decimal>(
                        type: "decimal(18,2)",
                        precision: 18,
                        scale: 2,
                        nullable: false,
                        comment: "Preço de venda do produto"
                    ),
                    CreatedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false,
                        defaultValueSql: "GETUTCDATE()",
                        comment: "Data de criação do produto"
                    ),
                    UpdatedAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: true,
                        comment: "Data da última modificação"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "Stores",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(
                        type: "nvarchar(255)",
                        maxLength: 255,
                        nullable: false,
                        comment: "Nome da loja/livraria"
                    ),
                    Address = table.Column<string>(
                        type: "nvarchar(500)",
                        maxLength: 500,
                        nullable: false,
                        comment: "Endereço da loja"
                    ),
                    City = table.Column<string>(
                        type: "nvarchar(100)",
                        maxLength: 100,
                        nullable: false,
                        comment: "Cidade onde está localizada"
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
                    table.PrimaryKey("PK_Stores", x => x.Id);
                }
            );

            migrationBuilder.CreateTable(
                name: "ProductStores",
                columns: table => new
                {
                    Id = table
                        .Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    StoreId = table.Column<int>(type: "int", nullable: false),
                    StockQuantity = table.Column<int>(
                        type: "int",
                        nullable: false,
                        comment: "Quantidade em estoque deste produto nesta loja"
                    ),
                    AddedToStoreAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: false,
                        defaultValueSql: "GETUTCDATE()",
                        comment: "Data em que o produto foi adicionado ao estoque"
                    ),
                    LastStockUpdateAt = table.Column<DateTime>(
                        type: "datetime2",
                        nullable: true,
                        comment: "Data da última atualização de estoque"
                    ),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductStores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProductStore_Product",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                    table.ForeignKey(
                        name: "FK_ProductStore_Store",
                        column: x => x.StoreId,
                        principalTable: "Stores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade
                    );
                }
            );

            migrationBuilder.CreateIndex(
                name: "IX_Products_ISBN",
                table: "Products",
                column: "ISBN",
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_Products_Title",
                table: "Products",
                column: "Title"
            );

            migrationBuilder.CreateIndex(
                name: "IX_ProductStore_Unique",
                table: "ProductStores",
                columns: new[] { "ProductId", "StoreId" },
                unique: true
            );

            migrationBuilder.CreateIndex(
                name: "IX_ProductStores_StoreId",
                table: "ProductStores",
                column: "StoreId"
            );

            migrationBuilder.CreateIndex(name: "IX_Stores_City", table: "Stores", column: "City");

            migrationBuilder.CreateIndex(name: "IX_Stores_Name", table: "Stores", column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "ProductStores");

            migrationBuilder.DropTable(name: "Products");

            migrationBuilder.DropTable(name: "Stores");
        }
    }
}
