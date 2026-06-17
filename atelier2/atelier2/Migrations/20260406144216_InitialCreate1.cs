using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace atelier2.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "name",
                table: "authors",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "firstName",
                table: "authors",
                newName: "FirstName");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "authors",
                newName: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "authors",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                table: "authors",
                newName: "firstName");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "authors",
                newName: "id");
        }
    }
}
