using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagementSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDefaultAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Insert default admin user
            // Password: Admin123! (BCrypt hashed)
            // RoleId: 1 (Admin role)
            migrationBuilder.Sql(@"
                INSERT INTO Users (Username, Email, PasswordHash, RoleId) 
                VALUES ('admin', 'admin@school.com', '$2b$11$yuDM8f7H1ycWA1dMSv0Y8uEdrDhWIVFOQArGl2.sB7vvgi/1wNqTG', 1)
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove the default admin user
            migrationBuilder.Sql("DELETE FROM Users WHERE Username = 'admin' AND Email = 'admin@school.com'");
        }
    }
}
