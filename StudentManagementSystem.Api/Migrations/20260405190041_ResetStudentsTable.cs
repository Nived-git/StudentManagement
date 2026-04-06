using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagementSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class ResetStudentsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Reset the Students table by deleting all existing student data
            migrationBuilder.Sql("DELETE FROM Students");
            
            // Reset identity column to start from 1
            migrationBuilder.Sql("DBCC CHECKIDENT ('Students', RESEED, 0)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
