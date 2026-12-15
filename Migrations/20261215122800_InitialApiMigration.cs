using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LocationVoitures.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialApiMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn("name", "Voitures", "Marque");

            migrationBuilder.AlterColumn<string>(
                name: "Modele",
                table: "Voitures",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "Annee",
                table: "Voitures",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CategoryVoitureId",
                table: "Voitures",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "EstDisponible",
                table: "Voitures",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>("Marque", "Voitures", type: "nvarchar(50)", maxLength: 50, nullable: false, oldClrType: typeof(string), oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "Matricule",
                table: "Voitures",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "PrixJour",
                table: "Voitures",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "CategoriesVoitures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Libelle = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriesVoitures", x => x.Id);
                });

            migrationBuilder.Sql("""
                INSERT INTO CategoriesVoitures (Libelle, Description)
                VALUES (N'À classer', N'Ancienne flotte. Année, tarif et matricule provisoires à vérifier.');
                UPDATE Voitures SET CategoryVoitureId = CAST(SCOPE_IDENTITY() AS int),
                    Matricule = CONCAT('TP-', Id), Annee = 2023, PrixJour = 85;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Voitures_CategoryVoitureId",
                table: "Voitures",
                column: "CategoryVoitureId");

            migrationBuilder.AddForeignKey(
                name: "FK_Voitures_CategoriesVoitures_CategoryVoitureId",
                table: "Voitures",
                column: "CategoryVoitureId",
                principalTable: "CategoriesVoitures",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Voitures_CategoriesVoitures_CategoryVoitureId",
                table: "Voitures");

            migrationBuilder.DropTable(
                name: "CategoriesVoitures");

            migrationBuilder.DropIndex(
                name: "IX_Voitures_CategoryVoitureId",
                table: "Voitures");

            migrationBuilder.DropColumn(
                name: "Annee",
                table: "Voitures");

            migrationBuilder.DropColumn(
                name: "CategoryVoitureId",
                table: "Voitures");

            migrationBuilder.DropColumn(
                name: "EstDisponible",
                table: "Voitures");

            migrationBuilder.RenameColumn("Marque", "Voitures", "name");

            migrationBuilder.DropColumn(
                name: "Matricule",
                table: "Voitures");

            migrationBuilder.DropColumn(
                name: "PrixJour",
                table: "Voitures");

            migrationBuilder.AlterColumn<string>(
                name: "Modele",
                table: "Voitures",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>("name", "Voitures", type: "nvarchar(max)", nullable: false, oldClrType: typeof(string), oldType: "nvarchar(50)", oldMaxLength: 50);
        }
    }
}

