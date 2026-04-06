using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Data.Migrations.StoreMigrations
{
    /// <inheritdoc />
    public partial class AddLabIdToRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LabId",
                table: "Requests",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE r
                SET r.LabId = d.LabId
                FROM Requests r
                INNER JOIN Devices d ON r.DeviceId = d.Id
                WHERE r.LabId IS NULL;

                IF EXISTS (SELECT 1 FROM Requests WHERE LabId IS NULL)
                BEGIN
                    DECLARE @FallbackLabId int = (SELECT TOP(1) Id FROM Labs ORDER BY Id);

                    IF @FallbackLabId IS NULL
                        THROW 50000, 'Cannot set LabId for existing Requests because Labs is empty.', 1;

                    UPDATE Requests
                    SET LabId = @FallbackLabId
                    WHERE LabId IS NULL;
                END
            ");

            migrationBuilder.AlterColumn<int>(
                name: "LabId",
                table: "Requests",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Requests_LabId",
                table: "Requests",
                column: "LabId");

            migrationBuilder.AddForeignKey(
                name: "FK_Requests_Labs_LabId",
                table: "Requests",
                column: "LabId",
                principalTable: "Labs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Requests_Labs_LabId",
                table: "Requests");

            migrationBuilder.DropIndex(
                name: "IX_Requests_LabId",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "LabId",
                table: "Requests");
        }
    }
}
