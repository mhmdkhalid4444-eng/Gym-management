using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagmet.DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixEmailConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "EmailCheck1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "EmailCheck",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "EmailCheck1",
                table: "Trainers",
                sql: "Email LIKE '%@%.%'");

            migrationBuilder.AddCheckConstraint(
                name: "EmailCheck",
                table: "Members",
                sql: "Email LIKE '%@%.%'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "EmailCheck1",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "EmailCheck",
                table: "Members");

            migrationBuilder.AddCheckConstraint(
                name: "EmailCheck1",
                table: "Trainers",
                sql: "Email LIKE '_@_%._%'");

            migrationBuilder.AddCheckConstraint(
                name: "EmailCheck",
                table: "Members",
                sql: "Email LIKE '_@_%._%'");
        }
    }
}
