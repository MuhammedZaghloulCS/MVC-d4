using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace D2.Migrations
{
    /// <inheritdoc />
    public partial class addDbSets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Course_Department_ID",
                table: "Course");

            migrationBuilder.DropForeignKey(
                name: "FK_CrsResult_Course_CrsId",
                table: "CrsResult");

            migrationBuilder.DropForeignKey(
                name: "FK_CrsResult_Trainee_TraineeId",
                table: "CrsResult");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructor_Course_CrsId",
                table: "Instructor");

            migrationBuilder.DropForeignKey(
                name: "FK_Instructor_Department_DeptId",
                table: "Instructor");

            migrationBuilder.DropForeignKey(
                name: "FK_Trainee_Department_DeptId",
                table: "Trainee");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Trainee",
                table: "Trainee");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Instructor",
                table: "Instructor");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Department",
                table: "Department");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CrsResult",
                table: "CrsResult");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Course",
                table: "Course");

            migrationBuilder.RenameTable(
                name: "Trainee",
                newName: "trainees");

            migrationBuilder.RenameTable(
                name: "Instructor",
                newName: "instructors");

            migrationBuilder.RenameTable(
                name: "Department",
                newName: "departments");

            migrationBuilder.RenameTable(
                name: "CrsResult",
                newName: "crsResults");

            migrationBuilder.RenameTable(
                name: "Course",
                newName: "courses");

            migrationBuilder.RenameIndex(
                name: "IX_Trainee_DeptId",
                table: "trainees",
                newName: "IX_trainees_DeptId");

            migrationBuilder.RenameIndex(
                name: "IX_Instructor_DeptId",
                table: "instructors",
                newName: "IX_instructors_DeptId");

            migrationBuilder.RenameIndex(
                name: "IX_Instructor_CrsId",
                table: "instructors",
                newName: "IX_instructors_CrsId");

            migrationBuilder.RenameIndex(
                name: "IX_CrsResult_TraineeId",
                table: "crsResults",
                newName: "IX_crsResults_TraineeId");

            migrationBuilder.RenameIndex(
                name: "IX_CrsResult_CrsId",
                table: "crsResults",
                newName: "IX_crsResults_CrsId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_trainees",
                table: "trainees",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_instructors",
                table: "instructors",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_departments",
                table: "departments",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_crsResults",
                table: "crsResults",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_courses",
                table: "courses",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_courses_departments_ID",
                table: "courses",
                column: "ID",
                principalTable: "departments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_crsResults_courses_CrsId",
                table: "crsResults",
                column: "CrsId",
                principalTable: "courses",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_crsResults_trainees_TraineeId",
                table: "crsResults",
                column: "TraineeId",
                principalTable: "trainees",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_instructors_courses_CrsId",
                table: "instructors",
                column: "CrsId",
                principalTable: "courses",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_instructors_departments_DeptId",
                table: "instructors",
                column: "DeptId",
                principalTable: "departments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_trainees_departments_DeptId",
                table: "trainees",
                column: "DeptId",
                principalTable: "departments",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_courses_departments_ID",
                table: "courses");

            migrationBuilder.DropForeignKey(
                name: "FK_crsResults_courses_CrsId",
                table: "crsResults");

            migrationBuilder.DropForeignKey(
                name: "FK_crsResults_trainees_TraineeId",
                table: "crsResults");

            migrationBuilder.DropForeignKey(
                name: "FK_instructors_courses_CrsId",
                table: "instructors");

            migrationBuilder.DropForeignKey(
                name: "FK_instructors_departments_DeptId",
                table: "instructors");

            migrationBuilder.DropForeignKey(
                name: "FK_trainees_departments_DeptId",
                table: "trainees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_trainees",
                table: "trainees");

            migrationBuilder.DropPrimaryKey(
                name: "PK_instructors",
                table: "instructors");

            migrationBuilder.DropPrimaryKey(
                name: "PK_departments",
                table: "departments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_crsResults",
                table: "crsResults");

            migrationBuilder.DropPrimaryKey(
                name: "PK_courses",
                table: "courses");

            migrationBuilder.RenameTable(
                name: "trainees",
                newName: "Trainee");

            migrationBuilder.RenameTable(
                name: "instructors",
                newName: "Instructor");

            migrationBuilder.RenameTable(
                name: "departments",
                newName: "Department");

            migrationBuilder.RenameTable(
                name: "crsResults",
                newName: "CrsResult");

            migrationBuilder.RenameTable(
                name: "courses",
                newName: "Course");

            migrationBuilder.RenameIndex(
                name: "IX_trainees_DeptId",
                table: "Trainee",
                newName: "IX_Trainee_DeptId");

            migrationBuilder.RenameIndex(
                name: "IX_instructors_DeptId",
                table: "Instructor",
                newName: "IX_Instructor_DeptId");

            migrationBuilder.RenameIndex(
                name: "IX_instructors_CrsId",
                table: "Instructor",
                newName: "IX_Instructor_CrsId");

            migrationBuilder.RenameIndex(
                name: "IX_crsResults_TraineeId",
                table: "CrsResult",
                newName: "IX_CrsResult_TraineeId");

            migrationBuilder.RenameIndex(
                name: "IX_crsResults_CrsId",
                table: "CrsResult",
                newName: "IX_CrsResult_CrsId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Trainee",
                table: "Trainee",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Instructor",
                table: "Instructor",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Department",
                table: "Department",
                column: "ID");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CrsResult",
                table: "CrsResult",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Course",
                table: "Course",
                column: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Course_Department_ID",
                table: "Course",
                column: "ID",
                principalTable: "Department",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CrsResult_Course_CrsId",
                table: "CrsResult",
                column: "CrsId",
                principalTable: "Course",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CrsResult_Trainee_TraineeId",
                table: "CrsResult",
                column: "TraineeId",
                principalTable: "Trainee",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Instructor_Course_CrsId",
                table: "Instructor",
                column: "CrsId",
                principalTable: "Course",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Instructor_Department_DeptId",
                table: "Instructor",
                column: "DeptId",
                principalTable: "Department",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Trainee_Department_DeptId",
                table: "Trainee",
                column: "DeptId",
                principalTable: "Department",
                principalColumn: "ID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
