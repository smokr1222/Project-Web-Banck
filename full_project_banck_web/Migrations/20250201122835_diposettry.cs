using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace fullprojectbanckweb.Migrations
{
    /// <inheritdoc />
    public partial class diposettry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "diposet",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    accuntdiposet = table.Column<string>(name: "accunt_diposet", type: "nvarchar(max)", nullable: false),
                    diposetname = table.Column<string>(name: "diposet_name", type: "nvarchar(max)", nullable: false),
                    diposet = table.Column<double>(type: "float", nullable: false),
                    diposetdescription = table.Column<string>(name: "diposet_description", type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diposet", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "diposet");
        }
    }
}
