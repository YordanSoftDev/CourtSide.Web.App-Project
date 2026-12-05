using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CourtSide.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAColumnDisciplineInMatches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "CourtEnvironment",
                table: "Matches",
                type: "int",
                maxLength: 20,
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Discipline",
                table: "Matches",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: new Guid("4ca64b19-4391-d7c5-e9ca-65e7fd92852c"),
                column: "Discipline",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: new Guid("5a62f94a-b159-2481-c561-f7833294d5bf"),
                column: "Discipline",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: new Guid("7872fa47-2ab6-b5db-08f1-28fb010ba4c2"),
                column: "Discipline",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: new Guid("a6480acd-694c-5dcc-2097-f9ae525b59cf"),
                column: "Discipline",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: new Guid("e99c1474-ec33-0c11-36b5-c433231a568c"),
                column: "Discipline",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: new Guid("f284ecee-69a3-8195-c4a3-0efb290a82a2"),
                column: "Discipline",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Discipline",
                table: "Matches");

            migrationBuilder.AlterColumn<int>(
                name: "CourtEnvironment",
                table: "Matches",
                type: "int",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldMaxLength: 20);
        }
    }
}
