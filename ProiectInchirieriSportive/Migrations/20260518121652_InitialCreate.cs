using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace ProiectInchirieriSportive.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clienti",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nume = table.Column<string>(nullable: true),
                    Prenume = table.Column<string>(nullable: true),
                    Telefon = table.Column<string>(nullable: true),
                    Email = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clienti", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Echipamente",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Denumire = table.Column<string>(nullable: true),
                    Categorie = table.Column<string>(nullable: true),
                    PretPeZi = table.Column<decimal>(nullable: false),
                    StocTotal = table.Column<int>(nullable: false),
                    StocDisponibil = table.Column<int>(nullable: false),
                    Stare = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Echipamente", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Utilizatori",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Username = table.Column<string>(nullable: true),
                    Parola = table.Column<string>(nullable: true),
                    Rol = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilizatori", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Inchirieri",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ClientId = table.Column<int>(nullable: false),
                    EchipamentId = table.Column<int>(nullable: false),
                    DataInchiriere = table.Column<DateTime>(nullable: false),
                    DataReturnareEstimata = table.Column<DateTime>(nullable: false),
                    DataReturnareReala = table.Column<DateTime>(nullable: true),
                    CostTotal = table.Column<decimal>(nullable: false),
                    Status = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inchirieri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inchirieri_Clienti_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clienti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Inchirieri_Echipamente_EchipamentId",
                        column: x => x.EchipamentId,
                        principalTable: "Echipamente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Plati",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    InchiriereId = table.Column<int>(nullable: false),
                    Suma = table.Column<decimal>(nullable: false),
                    DataPlata = table.Column<DateTime>(nullable: false),
                    MetodaPlata = table.Column<string>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plati", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Plati_Inchirieri_InchiriereId",
                        column: x => x.InchiriereId,
                        principalTable: "Inchirieri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Echipamente",
                columns: new[] { "Id", "Categorie", "Denumire", "PretPeZi", "Stare", "StocDisponibil", "StocTotal" },
                values: new object[] { 1, "Biciclete", "Bicicleta MTB", 50m, "Buna", 10, 10 });

            migrationBuilder.InsertData(
                table: "Echipamente",
                columns: new[] { "Id", "Categorie", "Denumire", "PretPeZi", "Stare", "StocDisponibil", "StocTotal" },
                values: new object[] { 2, "Schi", "Schiuri Atomic", 70m, "Foarte buna", 5, 5 });

            migrationBuilder.InsertData(
                table: "Echipamente",
                columns: new[] { "Id", "Categorie", "Denumire", "PretPeZi", "Stare", "StocDisponibil", "StocTotal" },
                values: new object[] { 3, "Camping", "Cort 4 persoane", 40m, "Buna", 8, 8 });

            migrationBuilder.InsertData(
                table: "Utilizatori",
                columns: new[] { "Id", "Parola", "Rol", "Username" },
                values: new object[] { 1, "admin", "Administrator", "admin" });

            migrationBuilder.InsertData(
                table: "Utilizatori",
                columns: new[] { "Id", "Parola", "Rol", "Username" },
                values: new object[] { 2, "1234", "Angajat", "angajat" });

            migrationBuilder.CreateIndex(
                name: "IX_Inchirieri_ClientId",
                table: "Inchirieri",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Inchirieri_EchipamentId",
                table: "Inchirieri",
                column: "EchipamentId");

            migrationBuilder.CreateIndex(
                name: "IX_Plati_InchiriereId",
                table: "Plati",
                column: "InchiriereId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Plati");

            migrationBuilder.DropTable(
                name: "Utilizatori");

            migrationBuilder.DropTable(
                name: "Inchirieri");

            migrationBuilder.DropTable(
                name: "Clienti");

            migrationBuilder.DropTable(
                name: "Echipamente");
        }
    }
}
