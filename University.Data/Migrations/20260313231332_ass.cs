using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace University.Data.Migrations
{
    /// <inheritdoc />
    public partial class ass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                name: "Student");
        }
    }
}
