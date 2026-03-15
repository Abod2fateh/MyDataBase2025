using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace University.Data.Migrations
{
    /// <inheritdoc />
    public partial class initialcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Course",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Credit = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Course", x => x.CourseId);
                });

            migrationBuilder.CreateTable(
                name: "Student",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Course",
                columns: new[] { "CourseId", "Credit", "Name" },
                values: new object[,]
                {
                    { 1, 1, "C#" },
                    { 2, 5, "Sql" },
                    { 3, 6, "Entity" },
                    { 4, 8, "Api" },
                    { 5, 4, "OOP" }
                });

            migrationBuilder.InsertData(
                table: "Student",
                columns: new[] { "Id", "Email", "Name" },
                values: new object[,]
                {
                    { 1, "ismaeel.moussa1@gmail.com", "Ismaeel-Moussa" },
                    { 2, "fatehabdalsalam@gmail.com", "Abdulsalam-Fateh" },
                    { 3, "aeter520@gmail.com", "Ahmad-Thaer-Ater" },
                    { 4, "ihababuwardah@gmail.com", "Ihap-Abuwarda" },
                    { 5, "mohamadrimi12345@gmail.com", "Muhammed-Elrimi" },
                    { 6, "wasemalhariri13@gmail.com", "Wasem-Alhariri" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Student_Email",
                table: "Student",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Course");

            migrationBuilder.DropTable(
                name: "Student");
        }
    }
}
