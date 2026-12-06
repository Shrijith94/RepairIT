using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RepairIT.RepairService.Migrations
{
    /// <inheritdoc />
    public partial class AjoutOrdinateurId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrdinateurId",
                table: "Reparations",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Les réparations déjà enregistrées sont rattachées au premier ordinateur du catalogue
            migrationBuilder.Sql("""UPDATE "Reparations" SET "OrdinateurId" = 1 WHERE "OrdinateurId" = 0;""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrdinateurId",
                table: "Reparations");
        }
    }
}
