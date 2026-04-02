using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Data.Migrations.StoreMigrations
{
    /// <inheritdoc />
    public partial class FixDomainModelMappings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_appiontments_Users_TeacherId",
                table: "appiontments");

            migrationBuilder.DropForeignKey(
                name: "FK_appiontments_labs_LabId",
                table: "appiontments");

            migrationBuilder.DropForeignKey(
                name: "FK_applications_appiontments_AppointmentId",
                table: "applications");

            migrationBuilder.DropForeignKey(
                name: "FK_applications_timeslots_TimeSloteId",
                table: "applications");

            migrationBuilder.DropForeignKey(
                name: "FK_buildings_Users_AdminId",
                table: "buildings");

            migrationBuilder.DropForeignKey(
                name: "FK_devices_Users_AdminId",
                table: "devices");

            migrationBuilder.DropForeignKey(
                name: "FK_devices_labs_LabId",
                table: "devices");

            migrationBuilder.DropForeignKey(
                name: "FK_devices_software_devices_DeviceId",
                table: "devices_software");

            migrationBuilder.DropForeignKey(
                name: "FK_devices_software_softwares_SoftwareId",
                table: "devices_software");

            migrationBuilder.DropForeignKey(
                name: "FK_hardwares_Users_AdminId",
                table: "hardwares");

            migrationBuilder.DropForeignKey(
                name: "FK_images_labs_LabId",
                table: "images");

            migrationBuilder.DropForeignKey(
                name: "FK_labs_Users_AdminId",
                table: "labs");

            migrationBuilder.DropForeignKey(
                name: "FK_labs_buildings_BuildingId",
                table: "labs");

            migrationBuilder.DropForeignKey(
                name: "FK_mintorReports_Users_AdminId",
                table: "mintorReports");

            migrationBuilder.DropForeignKey(
                name: "FK_mintorReports_Users_TeatcherId",
                table: "mintorReports");

            migrationBuilder.DropForeignKey(
                name: "FK_softwares_Users_AdminId",
                table: "softwares");

            migrationBuilder.DropForeignKey(
                name: "FK_studentIssues_Users_AdminId",
                table: "studentIssues");

            migrationBuilder.DropForeignKey(
                name: "FK_studentIssues_Users_UserId",
                table: "studentIssues");

            migrationBuilder.DropForeignKey(
                name: "FK_timeslots_Users_AdminId",
                table: "timeslots");

            migrationBuilder.DropTable(
                name: "DeviceHardware");

            migrationBuilder.DropPrimaryKey(
                name: "PK_timeslots",
                table: "timeslots");

            migrationBuilder.DropPrimaryKey(
                name: "PK_studentIssues",
                table: "studentIssues");

            migrationBuilder.DropPrimaryKey(
                name: "PK_softwares",
                table: "softwares");

            migrationBuilder.DropPrimaryKey(
                name: "PK_mintorReports",
                table: "mintorReports");

            migrationBuilder.DropPrimaryKey(
                name: "PK_labs",
                table: "labs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_images",
                table: "images");

            migrationBuilder.DropPrimaryKey(
                name: "PK_hardwares",
                table: "hardwares");

            migrationBuilder.DropPrimaryKey(
                name: "PK_devices_software",
                table: "devices_software");

            migrationBuilder.DropPrimaryKey(
                name: "PK_devices",
                table: "devices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_buildings",
                table: "buildings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_applications",
                table: "applications");

            migrationBuilder.DropIndex(
                name: "IX_applications_AppointmentId",
                table: "applications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_appiontments",
                table: "appiontments");

            migrationBuilder.DropColumn(
                name: "HasBoard",
                table: "labs");

            migrationBuilder.DropColumn(
                name: "HasSoundSystem",
                table: "labs");

            migrationBuilder.RenameTable(
                name: "timeslots",
                newName: "Timeslots");

            migrationBuilder.RenameTable(
                name: "studentIssues",
                newName: "StudentIssues");

            migrationBuilder.RenameTable(
                name: "softwares",
                newName: "Softwares");

            migrationBuilder.RenameTable(
                name: "mintorReports",
                newName: "MintorReports");

            migrationBuilder.RenameTable(
                name: "labs",
                newName: "Labs");

            migrationBuilder.RenameTable(
                name: "images",
                newName: "Images");

            migrationBuilder.RenameTable(
                name: "hardwares",
                newName: "Hardwares");

            migrationBuilder.RenameTable(
                name: "devices_software",
                newName: "Devices_software");

            migrationBuilder.RenameTable(
                name: "devices",
                newName: "Devices");

            migrationBuilder.RenameTable(
                name: "buildings",
                newName: "Buildings");

            migrationBuilder.RenameTable(
                name: "applications",
                newName: "Applications");

            migrationBuilder.RenameTable(
                name: "appiontments",
                newName: "Appiontments");

            migrationBuilder.RenameIndex(
                name: "IX_timeslots_AdminId",
                table: "Timeslots",
                newName: "IX_Timeslots_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_studentIssues_UserId",
                table: "StudentIssues",
                newName: "IX_StudentIssues_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_studentIssues_AdminId",
                table: "StudentIssues",
                newName: "IX_StudentIssues_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_softwares_AdminId",
                table: "Softwares",
                newName: "IX_Softwares_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_mintorReports_TeatcherId",
                table: "MintorReports",
                newName: "IX_MintorReports_TeatcherId");

            migrationBuilder.RenameIndex(
                name: "IX_mintorReports_AdminId",
                table: "MintorReports",
                newName: "IX_MintorReports_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_labs_BuildingId",
                table: "Labs",
                newName: "IX_Labs_BuildingId");

            migrationBuilder.RenameIndex(
                name: "IX_labs_AdminId",
                table: "Labs",
                newName: "IX_Labs_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_images_LabId",
                table: "Images",
                newName: "IX_Images_LabId");

            migrationBuilder.RenameIndex(
                name: "IX_hardwares_AdminId",
                table: "Hardwares",
                newName: "IX_Hardwares_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_devices_software_SoftwareId",
                table: "Devices_software",
                newName: "IX_Devices_software_SoftwareId");

            migrationBuilder.RenameIndex(
                name: "IX_devices_LabId",
                table: "Devices",
                newName: "IX_Devices_LabId");

            migrationBuilder.RenameIndex(
                name: "IX_devices_AdminId",
                table: "Devices",
                newName: "IX_Devices_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_buildings_AdminId",
                table: "Buildings",
                newName: "IX_Buildings_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_appiontments_TeacherId",
                table: "Appiontments",
                newName: "IX_Appiontments_TeacherId");

            migrationBuilder.RenameIndex(
                name: "IX_appiontments_LabId",
                table: "Appiontments",
                newName: "IX_Appiontments_LabId");

            migrationBuilder.AddColumn<int>(
                name: "EndTime",
                table: "Timeslots",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "StartTime",
                table: "Timeslots",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Capacity",
                table: "Labs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "Labs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Floor",
                table: "Labs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Buildings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FloorDistribution",
                table: "Buildings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Timeslots",
                table: "Timeslots",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_StudentIssues",
                table: "StudentIssues",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Softwares",
                table: "Softwares",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_MintorReports",
                table: "MintorReports",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Labs",
                table: "Labs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Images",
                table: "Images",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Hardwares",
                table: "Hardwares",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Devices_software",
                table: "Devices_software",
                columns: new[] { "DeviceId", "SoftwareId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Devices",
                table: "Devices",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Buildings",
                table: "Buildings",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Applications",
                table: "Applications",
                columns: new[] { "AppointmentId", "TimeSloteId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Appiontments",
                table: "Appiontments",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Discription = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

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
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Devices_Hardware_Hardwares_HardwareId",
                        column: x => x.HardwareId,
                        principalTable: "Hardwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Facilities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Facilities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    LabId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reports_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reports_Labs_LabId",
                        column: x => x.LabId,
                        principalTable: "Labs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reports_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Requests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    DeviceId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Requests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Requests_Devices_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "Devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Requests_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Labs_Facilities",
                columns: table => new
                {
                    LabId = table.Column<int>(type: "int", nullable: false),
                    FacilityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Labs_Facilities", x => new { x.LabId, x.FacilityId });
                    table.ForeignKey(
                        name: "FK_Labs_Facilities_Facilities_FacilityId",
                        column: x => x.FacilityId,
                        principalTable: "Facilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Labs_Facilities_Labs_LabId",
                        column: x => x.LabId,
                        principalTable: "Labs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Labs_CategoryId",
                table: "Labs",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Applications_TimeSloteId",
                table: "Applications",
                column: "TimeSloteId");

            migrationBuilder.CreateIndex(
                name: "IX_Devices_Hardware_HardwareId",
                table: "Devices_Hardware",
                column: "HardwareId");

            migrationBuilder.CreateIndex(
                name: "IX_Labs_Facilities_FacilityId",
                table: "Labs_Facilities",
                column: "FacilityId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_DeviceId",
                table: "Reports",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_LabId",
                table: "Reports",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_UserId",
                table: "Reports",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_DeviceId",
                table: "Requests",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_UserId",
                table: "Requests",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appiontments_Labs_LabId",
                table: "Appiontments",
                column: "LabId",
                principalTable: "Labs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appiontments_Users_TeacherId",
                table: "Appiontments",
                column: "TeacherId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_Appiontments_AppointmentId",
                table: "Applications",
                column: "AppointmentId",
                principalTable: "Appiontments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_Timeslots_TimeSloteId",
                table: "Applications",
                column: "TimeSloteId",
                principalTable: "Timeslots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Buildings_Users_AdminId",
                table: "Buildings",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_Labs_LabId",
                table: "Devices",
                column: "LabId",
                principalTable: "Labs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_Users_AdminId",
                table: "Devices",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_software_Devices_DeviceId",
                table: "Devices_software",
                column: "DeviceId",
                principalTable: "Devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Devices_software_Softwares_SoftwareId",
                table: "Devices_software",
                column: "SoftwareId",
                principalTable: "Softwares",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Hardwares_Users_AdminId",
                table: "Hardwares",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Images_Labs_LabId",
                table: "Images",
                column: "LabId",
                principalTable: "Labs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Labs_Buildings_BuildingId",
                table: "Labs",
                column: "BuildingId",
                principalTable: "Buildings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Labs_Categories_CategoryId",
                table: "Labs",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Labs_Users_AdminId",
                table: "Labs",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MintorReports_Users_AdminId",
                table: "MintorReports",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MintorReports_Users_TeatcherId",
                table: "MintorReports",
                column: "TeatcherId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
                name: "FK_StudentIssues_Users_UserId",
                table: "StudentIssues",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Timeslots_Users_AdminId",
                table: "Timeslots",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appiontments_Labs_LabId",
                table: "Appiontments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appiontments_Users_TeacherId",
                table: "Appiontments");

            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Appiontments_AppointmentId",
                table: "Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Timeslots_TimeSloteId",
                table: "Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_Buildings_Users_AdminId",
                table: "Buildings");

            migrationBuilder.DropForeignKey(
                name: "FK_Devices_Labs_LabId",
                table: "Devices");

            migrationBuilder.DropForeignKey(
                name: "FK_Devices_Users_AdminId",
                table: "Devices");

            migrationBuilder.DropForeignKey(
                name: "FK_Devices_software_Devices_DeviceId",
                table: "Devices_software");

            migrationBuilder.DropForeignKey(
                name: "FK_Devices_software_Softwares_SoftwareId",
                table: "Devices_software");

            migrationBuilder.DropForeignKey(
                name: "FK_Hardwares_Users_AdminId",
                table: "Hardwares");

            migrationBuilder.DropForeignKey(
                name: "FK_Images_Labs_LabId",
                table: "Images");

            migrationBuilder.DropForeignKey(
                name: "FK_Labs_Buildings_BuildingId",
                table: "Labs");

            migrationBuilder.DropForeignKey(
                name: "FK_Labs_Categories_CategoryId",
                table: "Labs");

            migrationBuilder.DropForeignKey(
                name: "FK_Labs_Users_AdminId",
                table: "Labs");

            migrationBuilder.DropForeignKey(
                name: "FK_MintorReports_Users_AdminId",
                table: "MintorReports");

            migrationBuilder.DropForeignKey(
                name: "FK_MintorReports_Users_TeatcherId",
                table: "MintorReports");

            migrationBuilder.DropForeignKey(
                name: "FK_Softwares_Users_AdminId",
                table: "Softwares");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentIssues_Users_AdminId",
                table: "StudentIssues");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentIssues_Users_UserId",
                table: "StudentIssues");

            migrationBuilder.DropForeignKey(
                name: "FK_Timeslots_Users_AdminId",
                table: "Timeslots");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Devices_Hardware");

            migrationBuilder.DropTable(
                name: "Labs_Facilities");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "Requests");

            migrationBuilder.DropTable(
                name: "Facilities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Timeslots",
                table: "Timeslots");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StudentIssues",
                table: "StudentIssues");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Softwares",
                table: "Softwares");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MintorReports",
                table: "MintorReports");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Labs",
                table: "Labs");

            migrationBuilder.DropIndex(
                name: "IX_Labs_CategoryId",
                table: "Labs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Images",
                table: "Images");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Hardwares",
                table: "Hardwares");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Devices_software",
                table: "Devices_software");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Devices",
                table: "Devices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Buildings",
                table: "Buildings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Applications",
                table: "Applications");

            migrationBuilder.DropIndex(
                name: "IX_Applications_TimeSloteId",
                table: "Applications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Appiontments",
                table: "Appiontments");

            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "Timeslots");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "Timeslots");

            migrationBuilder.DropColumn(
                name: "Capacity",
                table: "Labs");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "Labs");

            migrationBuilder.DropColumn(
                name: "Floor",
                table: "Labs");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "FloorDistribution",
                table: "Buildings");

            migrationBuilder.RenameTable(
                name: "Timeslots",
                newName: "timeslots");

            migrationBuilder.RenameTable(
                name: "StudentIssues",
                newName: "studentIssues");

            migrationBuilder.RenameTable(
                name: "Softwares",
                newName: "softwares");

            migrationBuilder.RenameTable(
                name: "MintorReports",
                newName: "mintorReports");

            migrationBuilder.RenameTable(
                name: "Labs",
                newName: "labs");

            migrationBuilder.RenameTable(
                name: "Images",
                newName: "images");

            migrationBuilder.RenameTable(
                name: "Hardwares",
                newName: "hardwares");

            migrationBuilder.RenameTable(
                name: "Devices_software",
                newName: "devices_software");

            migrationBuilder.RenameTable(
                name: "Devices",
                newName: "devices");

            migrationBuilder.RenameTable(
                name: "Buildings",
                newName: "buildings");

            migrationBuilder.RenameTable(
                name: "Applications",
                newName: "applications");

            migrationBuilder.RenameTable(
                name: "Appiontments",
                newName: "appiontments");

            migrationBuilder.RenameIndex(
                name: "IX_Timeslots_AdminId",
                table: "timeslots",
                newName: "IX_timeslots_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentIssues_UserId",
                table: "studentIssues",
                newName: "IX_studentIssues_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentIssues_AdminId",
                table: "studentIssues",
                newName: "IX_studentIssues_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_Softwares_AdminId",
                table: "softwares",
                newName: "IX_softwares_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_MintorReports_TeatcherId",
                table: "mintorReports",
                newName: "IX_mintorReports_TeatcherId");

            migrationBuilder.RenameIndex(
                name: "IX_MintorReports_AdminId",
                table: "mintorReports",
                newName: "IX_mintorReports_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_Labs_BuildingId",
                table: "labs",
                newName: "IX_labs_BuildingId");

            migrationBuilder.RenameIndex(
                name: "IX_Labs_AdminId",
                table: "labs",
                newName: "IX_labs_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_Images_LabId",
                table: "images",
                newName: "IX_images_LabId");

            migrationBuilder.RenameIndex(
                name: "IX_Hardwares_AdminId",
                table: "hardwares",
                newName: "IX_hardwares_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_Devices_software_SoftwareId",
                table: "devices_software",
                newName: "IX_devices_software_SoftwareId");

            migrationBuilder.RenameIndex(
                name: "IX_Devices_LabId",
                table: "devices",
                newName: "IX_devices_LabId");

            migrationBuilder.RenameIndex(
                name: "IX_Devices_AdminId",
                table: "devices",
                newName: "IX_devices_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_Buildings_AdminId",
                table: "buildings",
                newName: "IX_buildings_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_Appiontments_TeacherId",
                table: "appiontments",
                newName: "IX_appiontments_TeacherId");

            migrationBuilder.RenameIndex(
                name: "IX_Appiontments_LabId",
                table: "appiontments",
                newName: "IX_appiontments_LabId");

            migrationBuilder.AddColumn<bool>(
                name: "HasBoard",
                table: "labs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasSoundSystem",
                table: "labs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_timeslots",
                table: "timeslots",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_studentIssues",
                table: "studentIssues",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_softwares",
                table: "softwares",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_mintorReports",
                table: "mintorReports",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_labs",
                table: "labs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_images",
                table: "images",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_hardwares",
                table: "hardwares",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_devices_software",
                table: "devices_software",
                column: "DeviceId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_devices",
                table: "devices",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_buildings",
                table: "buildings",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_applications",
                table: "applications",
                column: "TimeSloteId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_appiontments",
                table: "appiontments",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "DeviceHardware",
                columns: table => new
                {
                    DevicesId = table.Column<int>(type: "int", nullable: false),
                    HardwaresId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceHardware", x => new { x.DevicesId, x.HardwaresId });
                    table.ForeignKey(
                        name: "FK_DeviceHardware_devices_DevicesId",
                        column: x => x.DevicesId,
                        principalTable: "devices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeviceHardware_hardwares_HardwaresId",
                        column: x => x.HardwaresId,
                        principalTable: "hardwares",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_applications_AppointmentId",
                table: "applications",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceHardware_HardwaresId",
                table: "DeviceHardware",
                column: "HardwaresId");

            migrationBuilder.AddForeignKey(
                name: "FK_appiontments_Users_TeacherId",
                table: "appiontments",
                column: "TeacherId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_appiontments_labs_LabId",
                table: "appiontments",
                column: "LabId",
                principalTable: "labs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_applications_appiontments_AppointmentId",
                table: "applications",
                column: "AppointmentId",
                principalTable: "appiontments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_applications_timeslots_TimeSloteId",
                table: "applications",
                column: "TimeSloteId",
                principalTable: "timeslots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_buildings_Users_AdminId",
                table: "buildings",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_devices_Users_AdminId",
                table: "devices",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_devices_labs_LabId",
                table: "devices",
                column: "LabId",
                principalTable: "labs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_devices_software_devices_DeviceId",
                table: "devices_software",
                column: "DeviceId",
                principalTable: "devices",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_devices_software_softwares_SoftwareId",
                table: "devices_software",
                column: "SoftwareId",
                principalTable: "softwares",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_hardwares_Users_AdminId",
                table: "hardwares",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_images_labs_LabId",
                table: "images",
                column: "LabId",
                principalTable: "labs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_labs_Users_AdminId",
                table: "labs",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_labs_buildings_BuildingId",
                table: "labs",
                column: "BuildingId",
                principalTable: "buildings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_mintorReports_Users_AdminId",
                table: "mintorReports",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_mintorReports_Users_TeatcherId",
                table: "mintorReports",
                column: "TeatcherId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_softwares_Users_AdminId",
                table: "softwares",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_studentIssues_Users_AdminId",
                table: "studentIssues",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_studentIssues_Users_UserId",
                table: "studentIssues",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_timeslots_Users_AdminId",
                table: "timeslots",
                column: "AdminId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
