using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RepairIT.RepairService.Migrations
{
    /// <inheritdoc />
    public partial class AjoutTypeEtArchivage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EstArchivee",
                table: "Reparations",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Reparations",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Diagnostic");

            // Les anciens statuts Cloturee et Archivee n'existent plus
            migrationBuilder.Sql("""UPDATE "Reparations" SET "EstArchivee" = true WHERE "Statut" = 'Archivee';""");
            migrationBuilder.Sql("""UPDATE "Reparations" SET "Statut" = 'Termine' WHERE "Statut" IN ('Cloturee', 'Archivee');""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EstArchivee",
                table: "Reparations");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Reparations");
        }
    }
}
