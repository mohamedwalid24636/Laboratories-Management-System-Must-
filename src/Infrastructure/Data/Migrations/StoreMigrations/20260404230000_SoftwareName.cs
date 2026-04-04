using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Data.Migrations.StoreMigrations
{
    public partial class SoftwareName : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "jsonresponse",
                table: "Softwares",
                newName: "Name");

            migrationBuilder.Sql("UPDATE Softwares SET Name = '' WHERE Name IS NULL;");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Softwares",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Softwares",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Softwares",
                newName: "jsonresponse");
        }
    }
}