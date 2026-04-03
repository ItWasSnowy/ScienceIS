using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ScienceIS.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MiddleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Position = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AcademicDegree = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Department = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Journals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    ISSN = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Publisher = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Country = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Journals", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Publications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Abstract = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Year = table.Column<int>(type: "int", nullable: false),
                    JournalId = table.Column<int>(type: "int", nullable: true),
                    Volume = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Issue = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Pages = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DOI = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Publications_Journals_JournalId",
                        column: x => x.JournalId,
                        principalTable: "Journals",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PublicationAuthors",
                columns: table => new
                {
                    PublicationId = table.Column<int>(type: "int", nullable: false),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicationAuthors", x => new { x.PublicationId, x.EmployeeId });
                    table.ForeignKey(
                        name: "FK_PublicationAuthors_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PublicationAuthors_Publications_PublicationId",
                        column: x => x.PublicationId,
                        principalTable: "Publications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PublicationFiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    StoredFileName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FileSize = table.Column<long>(type: "bigint", nullable: false),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PublicationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublicationFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PublicationFiles_Publications_PublicationId",
                        column: x => x.PublicationId,
                        principalTable: "Publications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "AcademicDegree", "Department", "Email", "FirstName", "LastName", "MiddleName", "Phone", "Position" },
                values: new object[,]
                {
                    { 1, "д.ф.-м.н.", "Отдел теоретической физики", "ivanov@institute.ru", "Алексей", "Иванов", "Петрович", null, "Ведущий научный сотрудник" },
                    { 2, "к.х.н.", "Отдел химии", "petrova@institute.ru", "Мария", "Петрова", "Сергеевна", null, "Старший научный сотрудник" },
                    { 3, "к.ф.-м.н.", "Отдел теоретической физики", "sidorov@institute.ru", "Дмитрий", "Сидоров", "Иванович", null, "Научный сотрудник" }
                });

            migrationBuilder.InsertData(
                table: "Journals",
                columns: new[] { "Id", "Country", "ISSN", "Name", "Publisher" },
                values: new object[,]
                {
                    { 1, "Россия", "0869-5652", "Доклады Академии наук", "РАН" },
                    { 2, "Россия", "0042-1294", "Успехи физических наук", "РАН" },
                    { 3, "Россия", "0044-4510", "Журнал экспериментальной и теоретической физики", "РАН" },
                    { 4, "UK", "0028-0836", "Nature", "Springer Nature" },
                    { 5, "USA", "0036-8075", "Science", "AAAS" }
                });

            migrationBuilder.InsertData(
                table: "Publications",
                columns: new[] { "Id", "Abstract", "CreatedAt", "DOI", "Issue", "JournalId", "Pages", "Title", "Type", "Volume", "Year" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2023, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "3", 1, "45-52", "Исследование квантовых эффектов в наноструктурах", 0, "508", 2023 },
                    { 2, null, new DateTime(2023, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "7", 2, "721-740", "Новые методы синтеза полимерных материалов", 0, "193", 2023 },
                    { 3, null, new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "1", 3, "112-128", "Математическое моделирование процессов теплообмена", 0, "165", 2024 },
                    { 4, null, new DateTime(2024, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "1", 1, "15-23", "Влияние магнитного поля на свойства сверхпроводников", 0, "512", 2024 }
                });

            migrationBuilder.InsertData(
                table: "PublicationAuthors",
                columns: new[] { "EmployeeId", "PublicationId", "Order" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 3, 1, 2 },
                    { 2, 2, 1 },
                    { 1, 3, 1 },
                    { 3, 3, 2 },
                    { 1, 4, 2 },
                    { 3, 4, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PublicationAuthors_EmployeeId",
                table: "PublicationAuthors",
                column: "EmployeeId");

            migrationBuilder.CreateIndex(
                name: "IX_PublicationFiles_PublicationId",
                table: "PublicationFiles",
                column: "PublicationId");

            migrationBuilder.CreateIndex(
                name: "IX_Publications_JournalId",
                table: "Publications",
                column: "JournalId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PublicationAuthors");

            migrationBuilder.DropTable(
                name: "PublicationFiles");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Publications");

            migrationBuilder.DropTable(
                name: "Journals");
        }
    }
}
