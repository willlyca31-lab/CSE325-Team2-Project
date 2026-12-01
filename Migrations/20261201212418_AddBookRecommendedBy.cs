using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CSE325_Team2_Project.Migrations
{
    /// <inheritdoc />
    public partial class AddBookRecommendedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RecommendedByUserId",
                table: "Books",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Books_RecommendedByUserId",
                table: "Books",
                column: "RecommendedByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_AspNetUsers_RecommendedByUserId",
                table: "Books",
                column: "RecommendedByUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_AspNetUsers_RecommendedByUserId",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_RecommendedByUserId",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "RecommendedByUserId",
                table: "Books");
        }
    }
}
