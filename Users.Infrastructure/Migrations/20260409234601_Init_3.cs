using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Users.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Init_3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "phoneNumber_RegionCode",
                table: "users",
                newName: "PhoneNumber_RegionCode");

            migrationBuilder.RenameColumn(
                name: "phoneNumber_Number",
                table: "users",
                newName: "PhoneNumber_Number");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PhoneNumber_RegionCode",
                table: "users",
                newName: "phoneNumber_RegionCode");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber_Number",
                table: "users",
                newName: "phoneNumber_Number");
        }
    }
}
