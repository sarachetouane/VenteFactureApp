using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gestionVenteFact.Migrations
{
    /// <inheritdoc />
    public partial class AddCommandeFactureRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    IdCL = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.IdCL);
                });

            migrationBuilder.CreateTable(
                name: "Produits",
                columns: table => new
                {
                    IdPR = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Libelle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prix = table.Column<double>(type: "float", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Produits", x => x.IdPR);
                });

            migrationBuilder.CreateTable(
                name: "Commandes",
                columns: table => new
                {
                    IdCMD = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateCMD = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdCL = table.Column<int>(type: "int", nullable: false),
                    ClientIdCL = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commandes", x => x.IdCMD);
                    table.ForeignKey(
                        name: "FK_Commandes_Clients_ClientIdCL",
                        column: x => x.ClientIdCL,
                        principalTable: "Clients",
                        principalColumn: "IdCL",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BonCommandes",
                columns: table => new
                {
                    IdBon = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumBC = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdCMD = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BonCommandes", x => x.IdBon);
                    table.ForeignKey(
                        name: "FK_BonCommandes_Commandes_IdCMD",
                        column: x => x.IdCMD,
                        principalTable: "Commandes",
                        principalColumn: "IdCMD",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Factures",
                columns: table => new
                {
                    IdFC = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumFC = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateFC = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalHT = table.Column<double>(type: "float", nullable: false),
                    TotalTVA = table.Column<double>(type: "float", nullable: false),
                    TotalTTC = table.Column<double>(type: "float", nullable: false),
                    IdCMD = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Factures", x => x.IdFC);
                    table.ForeignKey(
                        name: "FK_Factures_Commandes_IdCMD",
                        column: x => x.IdCMD,
                        principalTable: "Commandes",
                        principalColumn: "IdCMD",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LigneCommandes",
                columns: table => new
                {
                    IdLC = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Quantite = table.Column<int>(type: "int", nullable: false),
                    PrixUnitaireHT = table.Column<double>(type: "float", nullable: false),
                    Tva = table.Column<double>(type: "float", nullable: false),
                    Remise = table.Column<double>(type: "float", nullable: false),
                    IdCMD = table.Column<int>(type: "int", nullable: false),
                    CommandeIdCMD = table.Column<int>(type: "int", nullable: false),
                    IdPR = table.Column<int>(type: "int", nullable: false),
                    ProduitIdPR = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LigneCommandes", x => x.IdLC);
                    table.ForeignKey(
                        name: "FK_LigneCommandes_Commandes_CommandeIdCMD",
                        column: x => x.CommandeIdCMD,
                        principalTable: "Commandes",
                        principalColumn: "IdCMD",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LigneCommandes_Produits_ProduitIdPR",
                        column: x => x.ProduitIdPR,
                        principalTable: "Produits",
                        principalColumn: "IdPR",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Paiements",
                columns: table => new
                {
                    IdP = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateP = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Montant = table.Column<double>(type: "float", nullable: false),
                    Reference = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdFC = table.Column<int>(type: "int", nullable: false),
                    FactureIdFC = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paiements", x => x.IdP);
                    table.ForeignKey(
                        name: "FK_Paiements_Factures_FactureIdFC",
                        column: x => x.FactureIdFC,
                        principalTable: "Factures",
                        principalColumn: "IdFC",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BonCommandes_IdCMD",
                table: "BonCommandes",
                column: "IdCMD",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_ClientIdCL",
                table: "Commandes",
                column: "ClientIdCL");

            migrationBuilder.CreateIndex(
                name: "IX_Factures_IdCMD",
                table: "Factures",
                column: "IdCMD",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LigneCommandes_CommandeIdCMD",
                table: "LigneCommandes",
                column: "CommandeIdCMD");

            migrationBuilder.CreateIndex(
                name: "IX_LigneCommandes_ProduitIdPR",
                table: "LigneCommandes",
                column: "ProduitIdPR");

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_FactureIdFC",
                table: "Paiements",
                column: "FactureIdFC");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BonCommandes");

            migrationBuilder.DropTable(
                name: "LigneCommandes");

            migrationBuilder.DropTable(
                name: "Paiements");

            migrationBuilder.DropTable(
                name: "Produits");

            migrationBuilder.DropTable(
                name: "Factures");

            migrationBuilder.DropTable(
                name: "Commandes");

            migrationBuilder.DropTable(
                name: "Clients");
        }
    }
}
