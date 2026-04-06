using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagementSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class ResetUsersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Reset the Users table by deleting all existing user data
            migrationBuilder.Sql("DELETE FROM Users");
            
            // Reset identity column to start from 1
            migrationBuilder.Sql("DBCC CHECKIDENT ('Users', RESEED, 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
