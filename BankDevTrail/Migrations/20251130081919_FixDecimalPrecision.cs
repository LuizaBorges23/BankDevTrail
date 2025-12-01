using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BankDevTrail.Migrations
{
    /// <inheritdoc />
    public partial class FixDecimalPrecision : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TargetAccountId",
                table: "Transactions",
                newName: "RemetenteId");

            migrationBuilder.RenameColumn(
                name: "OriginAccountId",
                table: "Transactions",
                newName: "DestinatarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RemetenteId",
                table: "Transactions",
                newName: "TargetAccountId");

            migrationBuilder.RenameColumn(
                name: "DestinatarioId",
                table: "Transactions",
                newName: "OriginAccountId");
        }
    }
}
