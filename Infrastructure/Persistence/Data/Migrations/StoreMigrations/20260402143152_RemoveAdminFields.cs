using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Data.Migrations.StoreMigrations
{
    /// <inheritdoc />
    public partial class RemoveAdminFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buildings_Users_AdminId",
                table: "Buildings");

            migrationBuilder.DropForeignKey(
                name: "FK_Devices_Users_AdminId",
                table: "Devices");

            migrationBuilder.DropForeignKey(
                name: "FK_Hardwares_Users_AdminId",
                table: "Hardwares");

            migrationBuilder.DropForeignKey(
                name: "FK_Labs_Users_AdminId",
                table: "Labs");

            migrationBuilder.DropForeignKey(
                name: "FK_Softwares_Users_AdminId",
                table: "Softwares");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentIssues_Users_AdminId",
                table: "StudentIssues");

            migrationBuilder.DropForeignKey(
                name: "FK_Timeslots_Users_AdminId",
                table: "Timeslots");

            migrationBuilder.DropIndex(
                name: "IX_Timeslots_AdminId",
                table: "Timeslots");

            migrationBuilder.DropIndex(
                name: "IX_StudentIssues_AdminId",
                table: "StudentIssues");

            migrationBuilder.DropIndex(
                name: "IX_Softwares_AdminId",
                table: "Softwares");

            migrationBuilder.DropIndex(
                name: "IX_Labs_AdminId",
                table: "Labs");

            migrationBuilder.DropIndex(
                name: "IX_Hardwares_AdminId",
                table: "Hardwares");

            migrationBuilder.DropIndex(
                name: "IX_Devices_AdminId",
                table: "Devices");

            migrationBuilder.DropIndex(
                name: "IX_Buildings_AdminId",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "Timeslots");

            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "StudentIssues");

            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "Softwares");

            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "Labs");

            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "Hardwares");

            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "Devices");

            migrationBuilder.DropColumn(
                name: "AdminId",
                table: "Buildings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                table: "Timeslots",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                table: "StudentIssues",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                table: "Softwares",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                table: "Labs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                table: "Hardwares",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                table: "Devices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdminId",
                table: "Buildings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Timeslots_AdminId",
                table: "Timeslots",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentIssues_AdminId",
                table: "StudentIssues",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_Softwares_AdminId",
                table: "Softwares",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_Labs_AdminId",
                table: "Labs",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_Hardwares_AdminId",
                table: "Hardwares",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_AdminId",
                table: "Devices",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_Buildings_AdminId",
                table: "Buildings",
                column: "AdminId");

            migrationBuilder.AddForeignKey(
                name: "FK_Buildings_Users_AdminId",
                table: "Buildings",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_Users_AdminId",
                table: "Devices",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Hardwares_Users_AdminId",
                table: "Hardwares",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Labs_Users_AdminId",
                table: "Labs",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Softwares_Users_AdminId",
                table: "Softwares",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentIssues_Users_AdminId",
                table: "StudentIssues",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Timeslots_Users_AdminId",
                table: "Timeslots",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
