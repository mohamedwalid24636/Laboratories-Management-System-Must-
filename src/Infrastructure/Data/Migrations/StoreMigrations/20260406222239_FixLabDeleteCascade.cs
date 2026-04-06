using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Data.Migrations.StoreMigrations
{
    /// <inheritdoc />
    public partial class FixLabDeleteCascade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Appointments_AppointmentId",
                table: "Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_Devices_Hardware_Devices_DeviceId",
                table: "Devices_Hardware");

            migrationBuilder.DropForeignKey(
                name: "FK_Devices_software_Devices_DeviceId",
                table: "Devices_software");

            migrationBuilder.DropForeignKey(
                name: "FK_Labs_Facilities_Labs_LabId",
                table: "Labs_Facilities");

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_Appointments_AppointmentId",
                table: "Applications",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_Hardware_Devices_DeviceId",
                table: "Devices_Hardware",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_software_Devices_DeviceId",
                table: "Devices_software",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Labs_Facilities_Labs_LabId",
                table: "Labs_Facilities",
                column: "LabId",
                principalTable: "Labs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Appointments_AppointmentId",
                table: "Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_Devices_Hardware_Devices_DeviceId",
                table: "Devices_Hardware");

            migrationBuilder.DropForeignKey(
                name: "FK_Devices_software_Devices_DeviceId",
                table: "Devices_software");

            migrationBuilder.DropForeignKey(
                name: "FK_Labs_Facilities_Labs_LabId",
                table: "Labs_Facilities");

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_Appointments_AppointmentId",
                table: "Applications",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_Hardware_Devices_DeviceId",
                table: "Devices_Hardware",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_software_Devices_DeviceId",
                table: "Devices_software",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Labs_Facilities_Labs_LabId",
                table: "Labs_Facilities",
                column: "LabId",
                principalTable: "Labs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
