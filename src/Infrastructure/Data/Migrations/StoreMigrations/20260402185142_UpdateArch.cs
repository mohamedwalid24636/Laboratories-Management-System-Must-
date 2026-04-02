using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Data.Migrations.StoreMigrations
{
    /// <inheritdoc />
    public partial class UpdateArch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Appiontments_AppointmentId",
                table: "Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Timeslots_TimeSloteId",
                table: "Applications");

            migrationBuilder.DropTable(
                name: "Appiontments");

            migrationBuilder.DropTable(
                name: "MintorReports");

            migrationBuilder.DropColumn(
                name: "LabNumber",
                table: "Buildings");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "Buildings");

            migrationBuilder.RenameColumn(
                name: "TimeSloteId",
                table: "Applications",
                newName: "TimeSlotId");

            migrationBuilder.RenameIndex(
                name: "IX_Applications_TimeSloteId",
                table: "Applications",
                newName: "IX_Applications_TimeSlotId");

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReservationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TeacherId = table.Column<int>(type: "int", nullable: true),
                    LabId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Appointments_Labs_LabId",
                        column: x => x.LabId,
                        principalTable: "Labs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Appointments_Users_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MentorReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequiredSoftWare = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequiredHardWare = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdminId = table.Column<int>(type: "int", nullable: true),
                    TeatcherId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MentorReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MentorReports_Users_AdminId",
                        column: x => x.AdminId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MentorReports_Users_TeatcherId",
                        column: x => x.TeatcherId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_LabId",
                table: "Appointments",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_TeacherId",
                table: "Appointments",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_MentorReports_AdminId",
                table: "MentorReports",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_MentorReports_TeatcherId",
                table: "MentorReports",
                column: "TeatcherId");

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_Appointments_AppointmentId",
                table: "Applications",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_Timeslots_TimeSlotId",
                table: "Applications",
                column: "TimeSlotId",
                principalTable: "Timeslots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Appointments_AppointmentId",
                table: "Applications");

            migrationBuilder.DropForeignKey(
                name: "FK_Applications_Timeslots_TimeSlotId",
                table: "Applications");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "MentorReports");

            migrationBuilder.RenameColumn(
                name: "TimeSlotId",
                table: "Applications",
                newName: "TimeSloteId");

            migrationBuilder.RenameIndex(
                name: "IX_Applications_TimeSlotId",
                table: "Applications",
                newName: "IX_Applications_TimeSloteId");

            migrationBuilder.AddColumn<string>(
                name: "LabNumber",
                table: "Buildings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "Buildings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Appiontments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LabId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Purpose = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReservationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appiontments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Appiontments_Labs_LabId",
                        column: x => x.LabId,
                        principalTable: "Labs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Appiontments_Users_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MintorReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdminId = table.Column<int>(type: "int", nullable: true),
                    TeatcherId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RequiredHardWare = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequiredSoftWare = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MintorReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MintorReports_Users_AdminId",
                        column: x => x.AdminId,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MintorReports_Users_TeatcherId",
                        column: x => x.TeatcherId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appiontments_LabId",
                table: "Appiontments",
                column: "LabId");

            migrationBuilder.CreateIndex(
                name: "IX_Appiontments_TeacherId",
                table: "Appiontments",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_MintorReports_AdminId",
                table: "MintorReports",
                column: "AdminId");

            migrationBuilder.CreateIndex(
                name: "IX_MintorReports_TeatcherId",
                table: "MintorReports",
                column: "TeatcherId");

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
        }
    }
}
