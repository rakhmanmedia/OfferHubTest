using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OfferHubTest.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ChangeNameRegistrationDateColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RegisterationDate",
                table: "Offers",
                newName: "RegistrationDate");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "RegistrationDate",
                table: "Offers",
                newName: "RegisterationDate");
        }
    }
}
