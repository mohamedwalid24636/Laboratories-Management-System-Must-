using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Data.Migrations.StoreMigrations
{
    public partial class UpdateLabSchema : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FloorTemp",
                table: "Labs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(
                "UPDATE Labs SET FloorTemp = COALESCE(TRY_CONVERT(int, Floor), 0);");

            migrationBuilder.DropColumn(
                name: "Floor",
                table: "Labs");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "Labs");

            migrationBuilder.RenameColumn(
                name: "FloorTemp",
                table: "Labs",
                newName: "Floor");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FloorText",
                table: "Labs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: string.Empty);

            migrationBuilder.Sql(
                "UPDATE Labs SET FloorText = CONVERT(nvarchar(max), Floor);");

            migrationBuilder.DropColumn(
                name: "Floor",
                table: "Labs");

            migrationBuilder.RenameColumn(
                name: "FloorText",
                table: "Labs",
                newName: "Floor");

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "Labs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: string.Empty);
        }
    }
}