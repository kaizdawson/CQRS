using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRoomClean : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_enrollments_StudentId_CourseId_SemesterId",
                table: "enrollments");

            migrationBuilder.RenameColumn(
                name: "SemesterNumber",
                table: "courses",
                newName: "MinEnrollment");

            migrationBuilder.AddColumn<Guid>(
                name: "RoomId",
                table: "enrollments",
                type: "uuid",
                nullable: false);

            migrationBuilder.AddColumn<Guid>(
                name: "SemesterId",
                table: "courses",
                type: "uuid",
                nullable: false);

            migrationBuilder.CreateTable(
                name: "rooms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CourseId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_rooms_courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "courses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_enrollments_RoomId",
                table: "enrollments",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_enrollments_StudentId_RoomId",
                table: "enrollments",
                columns: new[] { "StudentId", "RoomId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_courses_SemesterId",
                table: "courses",
                column: "SemesterId");

            migrationBuilder.CreateIndex(
                name: "IX_rooms_CourseId",
                table: "rooms",
                column: "CourseId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_courses_semesters_SemesterId",
                table: "courses",
                column: "SemesterId",
                principalTable: "semesters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_enrollments_rooms_RoomId",
                table: "enrollments",
                column: "RoomId",
                principalTable: "rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_courses_semesters_SemesterId",
                table: "courses");

            migrationBuilder.DropForeignKey(
                name: "FK_enrollments_rooms_RoomId",
                table: "enrollments");

            migrationBuilder.DropTable(
                name: "rooms");

            migrationBuilder.DropIndex(
                name: "IX_enrollments_RoomId",
                table: "enrollments");

            migrationBuilder.DropIndex(
                name: "IX_enrollments_StudentId_RoomId",
                table: "enrollments");

            migrationBuilder.DropIndex(
                name: "IX_courses_SemesterId",
                table: "courses");

            migrationBuilder.DropColumn(
                name: "RoomId",
                table: "enrollments");

            migrationBuilder.DropColumn(
                name: "SemesterId",
                table: "courses");

            migrationBuilder.RenameColumn(
                name: "MinEnrollment",
                table: "courses",
                newName: "SemesterNumber");

            migrationBuilder.CreateIndex(
                name: "IX_enrollments_StudentId_CourseId_SemesterId",
                table: "enrollments",
                columns: new[] { "StudentId", "CourseId", "SemesterId" },
                unique: true);
        }
    }
}
