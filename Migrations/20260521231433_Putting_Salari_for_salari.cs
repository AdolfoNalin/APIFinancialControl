using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace APIFinancialContol.Migrations
{
    /// <inheritdoc />
    public partial class Putting_Salari_for_salari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Salari",
                table: "Client",
                newName: "Salary");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Salary",
                table: "Client",
                newName: "Salari");
        }
    }
}
