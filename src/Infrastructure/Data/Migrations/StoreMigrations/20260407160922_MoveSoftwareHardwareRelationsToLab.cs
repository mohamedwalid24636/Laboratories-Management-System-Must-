using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Data.Migrations.StoreMigrations
{
    /// <inheritdoc />
    public partial class MoveSoftwareHardwareRelationsToLab : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Devices_Hardware");

            migrationBuilder.DropTable(
                name: "Devices_software");

            migrationBuilder.CreateTable(
                name: "Labs_Hardware",
                columns: table => new
                {
                    LabId = table.Column<int>(type: "int", nullable: false),
                    HardwareId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Labs_Hardware", x => new { x.LabId, x.HardwareId });
                    table.ForeignKey(
                        name: "FK_Labs_Hardware_Hardwares_HardwareId",
                        column: x => x.HardwareId,
                        principalTable: "Hardwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Labs_Hardware_Labs_LabId",
                        column: x => x.LabId,
                        principalTable: "Labs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Labs_Software",
                columns: table => new
                {
                    LabId = table.Column<int>(type: "int", nullable: false),
                    SoftwareId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Labs_Software", x => new { x.LabId, x.SoftwareId });
                    table.ForeignKey(
                        name: "FK_Labs_Software_Labs_LabId",
                        column: x => x.LabId,
                        principalTable: "Labs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Labs_Software_Softwares_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "Softwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Labs_Hardware_HardwareId",
                table: "Labs_Hardware",
                column: "HardwareId");

            migrationBuilder.CreateIndex(
                name: "IX_Labs_Software_SoftwareId",
                table: "Labs_Software",
                column: "SoftwareId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Labs_Hardware");

            migrationBuilder.DropTable(
                name: "Labs_Software");

            migrationBuilder.CreateTable(
                name: "Devices_Hardware",
                columns: table => new
                {
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    HardwareId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devices_Hardware", x => new { x.DeviceId, x.HardwareId });
                    table.ForeignKey(
                        name: "FK_Devices_Hardware_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Devices_Hardware_Hardwares_HardwareId",
                        column: x => x.HardwareId,
                        principalTable: "Hardwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Devices_software",
                columns: table => new
                {
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    SoftwareId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devices_software", x => new { x.DeviceId, x.SoftwareId });
                    table.ForeignKey(
                        name: "FK_Devices_software_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Devices_software_Softwares_SoftwareId",
                        column: x => x.SoftwareId,
                        principalTable: "Softwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Devices_Hardware_HardwareId",
                table: "Devices_Hardware",
                column: "HardwareId");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_software_SoftwareId",
                table: "Devices_software",
                column: "SoftwareId");
        }
    }
}
