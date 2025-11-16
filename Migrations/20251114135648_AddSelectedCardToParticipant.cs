using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgilionBackend.Migrations
{
    /// <inheritdoc />
    public partial class AddSelectedCardToParticipant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SelectedCard",
                table: "Participants",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SelectedCard",
                table: "Participants");
        }
    }
}
