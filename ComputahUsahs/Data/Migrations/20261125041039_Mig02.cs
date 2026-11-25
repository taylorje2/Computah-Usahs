using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComputahUsahs.Data.Migrations
{
    /// <inheritdoc />
    public partial class Mig02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Role",
                table: "Contributors",
                newName: "ContributorRole");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ContributorRole",
                table: "Contributors",
                newName: "Role");
        }
    }
}
