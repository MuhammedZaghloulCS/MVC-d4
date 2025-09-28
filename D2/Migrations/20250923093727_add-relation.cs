using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace D2.Migrations
{
    /// <inheritdoc />
    public partial class addrelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_CrsResult_CrsId",
                table: "CrsResult",
                column: "CrsId");

            migrationBuilder.AddForeignKey(
                name: "FK_CrsResult_Course_CrsId",
                table: "CrsResult",
                column: "CrsId",
                principalTable: "Course",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CrsResult_Course_CrsId",
                table: "CrsResult");

            migrationBuilder.DropIndex(
                name: "IX_CrsResult_CrsId",
                table: "CrsResult");
        }
    }
}
