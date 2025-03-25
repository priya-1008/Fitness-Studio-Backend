using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessStudioBackend.Migrations
{
    /// <inheritdoc />
    public partial class Migration05 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TotalWarrenty",
                table: "EquipmentDetailsMasters",
                newName: "TotalWarranty");

            migrationBuilder.AlterColumn<string>(
                name: "MembershipDescription",
                table: "GymMemberShipMasters",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "GymWorkoutDetailsMasters",
                columns: table => new
                {
                    GymWorkoutDetailsID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GymWorkoutID = table.Column<int>(type: "int", nullable: false),
                    Weight = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExcerciseName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Reps = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GymWorkoutDetailsMasters", x => x.GymWorkoutDetailsID);
                });

            migrationBuilder.CreateTable(
                name: "GymWorkoutMappingMasters",
                columns: table => new
                {
                    GymWorkoutMappingID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GymWorkoutID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GymWorkoutMappingMasters", x => x.GymWorkoutMappingID);
                });

            migrationBuilder.CreateTable(
                name: "GymWorkoutMasters",
                columns: table => new
                {
                    GymWorkoutID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GymID = table.Column<int>(type: "int", nullable: false),
                    GymWorkoutTypeID = table.Column<int>(type: "int", nullable: false),
                    WorkoutDay = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GymWorkoutMasters", x => x.GymWorkoutID);
                });

            migrationBuilder.CreateTable(
                name: "GymWorkoutTypeMasters",
                columns: table => new
                {
                    GymWorkoutTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GymID = table.Column<int>(type: "int", nullable: false),
                    GymWorkoutType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<int>(type: "int", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GymWorkoutTypeMasters", x => x.GymWorkoutTypeID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GymWorkoutDetailsMasters");

            migrationBuilder.DropTable(
                name: "GymWorkoutMappingMasters");

            migrationBuilder.DropTable(
                name: "GymWorkoutMasters");

            migrationBuilder.DropTable(
                name: "GymWorkoutTypeMasters");

            migrationBuilder.RenameColumn(
                name: "TotalWarranty",
                table: "EquipmentDetailsMasters",
                newName: "TotalWarrenty");

            migrationBuilder.AlterColumn<string>(
                name: "MembershipDescription",
                table: "GymMemberShipMasters",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);
        }
    }
}
