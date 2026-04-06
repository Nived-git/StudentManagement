using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagementSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class FixAdminPasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Correct the seeded admin password hash for existing databases
            migrationBuilder.Sql(@"
                UPDATE Users
                SET PasswordHash = '$2b$11$yuDM8f7H1ycWA1dMSv0Y8uEdrDhWIVFOQArGl2.sB7vvgi/1wNqTG'
                WHERE Username = 'admin' AND Email = 'admin@school.com';
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No rollback for hashed password correction
        }
    }
}
