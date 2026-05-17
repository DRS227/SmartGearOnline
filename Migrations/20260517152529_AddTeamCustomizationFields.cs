using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartGearOnline.Migrations
{
    /// <inheritdoc />
    public partial class AddTeamCustomizationFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimaryColor",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondaryColor",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeamLogoUrl",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeamName",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "PrimaryColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "SecondaryColor",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "TeamLogoUrl",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "TeamName",
                table: "Products");
        }
    }
}
