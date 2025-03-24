using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessStudioBackend.Migrations
{
    /// <inheritdoc />
    public partial class Migration04 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "maintenances");

            migrationBuilder.DropPrimaryKey(
                name: "PK_equipmentDetailsMasters",
                table: "equipmentDetailsMasters");

            migrationBuilder.RenameTable(
                name: "equipmentDetailsMasters",
                newName: "EquipmentDetailsMasters");

            migrationBuilder.RenameColumn(
                name: "Image",
                table: "EquipmentDetailsMasters",
                newName: "EquipmentImage");

            migrationBuilder.AlterColumn<int>(
                name: "StaffType",
                table: "StaffMasters",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "EquipmentDetailsMasters",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "CreatedBy",
                table: "EquipmentDetailsMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "GymID",
                table: "EquipmentDetailsMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "EquipmentDetailsMasters",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "UpdatedBy",
                table: "EquipmentDetailsMasters",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_EquipmentDetailsMasters",
                table: "EquipmentDetailsMasters",
                column: "EquipmentID");

            migrationBuilder.CreateTable(
                name: "MaintenanceMasters",
                columns: table => new
                {
                    MaintenanceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaidPrice = table.Column<double>(type: "float", nullable: false),
                    EquipmentID = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaintenanceMasters", x => x.MaintenanceID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MaintenanceMasters");

            migrationBuilder.DropPrimaryKey(
                name: "PK_EquipmentDetailsMasters",
                table: "EquipmentDetailsMasters");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "EquipmentDetailsMasters");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "EquipmentDetailsMasters");

            migrationBuilder.DropColumn(
                name: "GymID",
                table: "EquipmentDetailsMasters");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "EquipmentDetailsMasters");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "EquipmentDetailsMasters");

            migrationBuilder.RenameTable(
                name: "EquipmentDetailsMasters",
                newName: "equipmentDetailsMasters");

            migrationBuilder.RenameColumn(
                name: "EquipmentImage",
                table: "equipmentDetailsMasters",
                newName: "Image");

            migrationBuilder.AlterColumn<string>(
                name: "StaffType",
                table: "StaffMasters",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddPrimaryKey(
                name: "PK_equipmentDetailsMasters",
                table: "equipmentDetailsMasters",
                column: "EquipmentID");

            migrationBuilder.CreateTable(
                name: "maintenances",
                columns: table => new
                {
                    MaintenanceID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EquipmentID = table.Column<int>(type: "int", nullable: false),
                    PaidPrice = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_maintenances", x => x.MaintenanceID);
                });
        }
    }
}
