using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace D2.Migrations
{
    /// <inheritdoc />
    public partial class seedinginst : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Instructor",
                columns: new[] { "ID", "Address", "CrsId", "DeptId", "Image", "Name", "Salary" },
                values: new object[,]
                {
                    { 1, "Cairo", null, null, "ahmed.png", "Ahmed Ali", 5000 },
                    { 2, "Alexandria", null, null, "sara.png", "Sara Mohamed", 5500 },
                    { 3, "Giza", null, null, "hossam.png", "Hossam Khaled", 6000 },
                    { 4, "Mansoura", null, null, "mona.png", "Mona Samir", 5200 },
                    { 5, "Aswan", null, null, "tamer.png", "Tamer Youssef", 5800 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Instructor",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Instructor",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Instructor",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Instructor",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Instructor",
                keyColumn: "ID",
                keyValue: 5);
        }
    }
}
