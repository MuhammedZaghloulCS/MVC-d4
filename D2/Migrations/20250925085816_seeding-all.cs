using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace D2.Migrations
{
    /// <inheritdoc />
    public partial class seedingall : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "departments",
                columns: new[] { "ID", "Manager", "Name" },
                values: new object[,]
                {
                    { 1, "Dr. Ali", "Computer Science" },
                    { 2, "Dr. Mona", "Information Systems" },
                    { 3, "Dr. Ahmed", "Software Engineering" },
                    { 4, "Dr. Sara", "Artificial Intelligence" },
                    { 5, "Dr. Karim", "Cyber Security" }
                });

            migrationBuilder.InsertData(
                table: "courses",
                columns: new[] { "ID", "Degree", "DeptId", "Hours", "MinDegree", "Name" },
                values: new object[,]
                {
                    { 1, 100, 1, 40, 50, "C# Programming" },
                    { 2, 100, 2, 45, 50, "Databases" },
                    { 3, 100, 3, 35, 50, "Operating Systems" },
                    { 4, 100, 4, 50, 60, "Machine Learning" },
                    { 5, 100, 5, 30, 55, "Network Security" }
                });

            migrationBuilder.InsertData(
                table: "trainees",
                columns: new[] { "ID", "Address", "DeptId", "Grade", "Image", "Name" },
                values: new object[,]
                {
                    { 1, "Cairo", 1, 85, "ali.png", "Ali" },
                    { 2, "Alexandria", 2, 90, "omar.png", "Omar" },
                    { 3, "Giza", 3, 75, "laila.png", "Laila" },
                    { 4, "Mansoura", 4, 95, "hana.png", "Hana" },
                    { 5, "Tanta", 5, 80, "mostafa.png", "Mostafa" }
                });

            migrationBuilder.InsertData(
                table: "crsResults",
                columns: new[] { "Id", "CrsId", "Degree", "TraineeId" },
                values: new object[,]
                {
                    { 1, 1, 85, 1 },
                    { 2, 2, 90, 2 },
                    { 3, 3, 75, 3 },
                    { 4, 4, 95, 4 },
                    { 5, 5, 80, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "crsResults",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "crsResults",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "crsResults",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "crsResults",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "crsResults",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "ID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "trainees",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "trainees",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "trainees",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "trainees",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "trainees",
                keyColumn: "ID",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "departments",
                keyColumn: "ID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "departments",
                keyColumn: "ID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "departments",
                keyColumn: "ID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "departments",
                keyColumn: "ID",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "departments",
                keyColumn: "ID",
                keyValue: 5);
        }
    }
}
