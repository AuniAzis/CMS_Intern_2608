using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMS_DataAccess.Migrations
{
    public partial class AddedEnrollmentTypeToEnrollment : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EnrollmentType",
                table: "Enrollments",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EnrollmentType",
                table: "Enrollments");
        }
    }
}
