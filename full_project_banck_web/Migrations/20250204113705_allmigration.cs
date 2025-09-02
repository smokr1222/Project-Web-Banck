using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fullprojectbanckweb.Migrations
{
    /// <inheritdoc />
    public partial class allmigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "permission",
                table: "accunt",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "permission",
                table: "accunt");
        }
    }
}
