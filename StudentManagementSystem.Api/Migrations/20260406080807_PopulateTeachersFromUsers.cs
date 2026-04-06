using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudentManagementSystem.Api.Migrations
{
    /// <inheritdoc />
    public partial class PopulateTeachersFromUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO Teachers (Name, Email, Age, Specialization, CreatedDate)
                SELECT u.Username, u.Email, 0, 'Not Specified', GETUTCDATE()
                FROM Users u
                INNER JOIN Roles r ON u.RoleId = r.Id
                WHERE r.Name = 'Teacher'
                AND NOT EXISTS (SELECT 1 FROM Teachers t WHERE t.Email = u.Email)
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM Teachers
                WHERE Email IN (
                    SELECT u.Email
                    FROM Users u
                    INNER JOIN Roles r ON u.RoleId = r.Id
                    WHERE r.Name = 'Teacher'
                )
            ");
        }
    }
}
