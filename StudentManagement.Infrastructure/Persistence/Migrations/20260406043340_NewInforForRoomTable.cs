using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagement.Infrastructure.Persistence.Migrations
{
    public partial class NewInforForRoomTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_rooms_CourseId",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "MaxEnrollment",
                table: "courses");

            migrationBuilder.DropColumn(
                name: "MinEnrollment",
                table: "courses");

            migrationBuilder.AddColumn<int>(
                name: "MaxEnrollment",
                table: "rooms",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinEnrollment",
                table: "rooms",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RoomCode",
                table: "rooms",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "rooms",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "NotStarted");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "GradeComponents",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_rooms_CourseId",
                table: "rooms",
                column: "CourseId");

            migrationBuilder.CreateIndex(
                name: "IX_rooms_RoomCode",
                table: "rooms",
                column: "RoomCode",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_rooms_CourseId",
                table: "rooms");

            migrationBuilder.DropIndex(
                name: "IX_rooms_RoomCode",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "MaxEnrollment",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "MinEnrollment",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "RoomCode",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "rooms");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "GradeComponents");

            migrationBuilder.AddColumn<int>(
                name: "MaxEnrollment",
                table: "courses",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinEnrollment",
                table: "courses",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_rooms_CourseId",
                table: "rooms",
                column: "CourseId",
                unique: true);
        }
    }
}