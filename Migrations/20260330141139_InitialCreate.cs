using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExoEntity.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bibliotheques",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bibliotheques", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "livres",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    titre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_livres", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Emprunts",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    dateEmprunt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    idLivre = table.Column<int>(type: "int", nullable: false),
                    idBibliotheque = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Emprunts", x => x.id);
                    table.ForeignKey(
                        name: "FK_Emprunts_bibliotheques_idBibliotheque",
                        column: x => x.idBibliotheque,
                        principalTable: "bibliotheques",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Emprunts_livres_idLivre",
                        column: x => x.idLivre,
                        principalTable: "livres",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Emprunts_idBibliotheque",
                table: "Emprunts",
                column: "idBibliotheque");

            migrationBuilder.CreateIndex(
                name: "IX_Emprunts_idLivre",
                table: "Emprunts",
                column: "idLivre");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Emprunts");

            migrationBuilder.DropTable(
                name: "bibliotheques");

            migrationBuilder.DropTable(
                name: "livres");
        }
    }
}
