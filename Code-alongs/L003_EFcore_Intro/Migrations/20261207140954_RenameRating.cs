using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace L003_EFcore_Intro.Migrations
{
    /// <inheritdoc />
    public partial class RenameRating : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Rating",
                table: "Blogs",
                newName: "RatingNewName");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RatingNewName",
                table: "Blogs",
                newName: "Rating");
        }
    }
}
