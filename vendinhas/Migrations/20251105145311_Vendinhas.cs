using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vendinhas.Migrations
{
    /// <inheritdoc />
    public partial class Vendinhas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantidade",
                table: "ProdutosDb");

            migrationBuilder.DropColumn(
                name: "Valor",
                table: "ProdutosDb");

            migrationBuilder.DropColumn(
                name: "ValorUnitario",
                table: "ProdutosDb");

            migrationBuilder.DropColumn(
                name: "ValorVenda",
                table: "ProdutosDb");

            migrationBuilder.CreateTable(
                name: "PacotesDb",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", nullable: false),
                    Foto = table.Column<string>(type: "TEXT", nullable: false),
                    Quantidade = table.Column<string>(type: "TEXT", nullable: false),
                    Estado = table.Column<string>(type: "TEXT", nullable: false),
                    DataAbertura = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataFecho = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PacotesDb", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProdutosDbCompras",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Valor = table.Column<decimal>(type: "TEXT", nullable: false),
                    ValorVenda = table.Column<decimal>(type: "TEXT", nullable: false),
                    ValorUnitario = table.Column<decimal>(type: "TEXT", nullable: false),
                    Quantidade = table.Column<int>(type: "INTEGER", nullable: false),
                    DataRegistro = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PrdodutosId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProdutosDbCompras", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProdutosDbCompras_ProdutosDb_PrdodutosId",
                        column: x => x.PrdodutosId,
                        principalTable: "ProdutosDb",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Empacotar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PacoteId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProdutoId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Empacotar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Empacotar_PacotesDb_PacoteId",
                        column: x => x.PacoteId,
                        principalTable: "PacotesDb",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Empacotar_ProdutosDb_ProdutoId",
                        column: x => x.ProdutoId,
                        principalTable: "ProdutosDb",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Empacotar_PacoteId",
                table: "Empacotar",
                column: "PacoteId");

            migrationBuilder.CreateIndex(
                name: "IX_Empacotar_ProdutoId",
                table: "Empacotar",
                column: "ProdutoId");

            migrationBuilder.CreateIndex(
                name: "IX_ProdutosDbCompras_PrdodutosId",
                table: "ProdutosDbCompras",
                column: "PrdodutosId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Empacotar");

            migrationBuilder.DropTable(
                name: "ProdutosDbCompras");

            migrationBuilder.DropTable(
                name: "PacotesDb");

            migrationBuilder.AddColumn<int>(
                name: "Quantidade",
                table: "ProdutosDb",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Valor",
                table: "ProdutosDb",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorUnitario",
                table: "ProdutosDb",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ValorVenda",
                table: "ProdutosDb",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
