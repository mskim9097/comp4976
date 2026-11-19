using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GrpcStudentsServer.Data.Migrations;

/// <inheritdoc />
public partial class _20261112181230_M1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Students",
            columns: table => new
            {
                StudentId = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                FirstName = table.Column<string>(type: "TEXT", nullable: false),
                LastName = table.Column<string>(type: "TEXT", nullable: false),
                School = table.Column<string>(type: "TEXT", nullable: false),
                Gender = table.Column<string>(type: "TEXT", nullable: false),
                DateOfBirth = table.Column<DateOnly>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Students", x => x.StudentId);
            });

        migrationBuilder.InsertData(
            table: "Students",
            columns: new[] { "StudentId", "DateOfBirth", "FirstName", "Gender", "LastName", "School" },
            values: new object[,]
            {
                { 1, new DateOnly(1998, 6, 12), "Tom", "Male", "Max", "Nursing" },
                { 2, new DateOnly(2001, 9, 23), "Ann", "Female", "Fay", "Mining" },
                { 3, new DateOnly(1995, 4, 17), "Joe", "Male", "Sun", "Nursing" },
                { 4, new DateOnly(1997, 12, 5), "Sue", "Female", "Fox", "Computing" },
                { 5, new DateOnly(1999, 7, 28), "Ben", "Male", "Ray", "Mining" },
                { 6, new DateOnly(2002, 2, 15), "Zoe", "Female", "Cox", "Business" },
                { 7, new DateOnly(2000, 10, 8), "Sam", "Male", "Ray", "Mining" },
                { 8, new DateOnly(1994, 3, 19), "Dan", "Male", "Ash", "Medicine" },
                { 9, new DateOnly(1996, 8, 30), "Pat", "Female", "Lee", "Computing" },
                { 10, new DateOnly(1993, 11, 25), "Kim", "Female", "Day", "Nursing" },
                { 11, new DateOnly(1999, 2, 14), "Tim", "Male", "Rex", "Computing" },
                { 12, new DateOnly(2000, 5, 19), "Rob", "Male", "Ram", "Nursing" },
                { 13, new DateOnly(1995, 8, 30), "Jan", "Female", "Fry", "Mining" },
                { 14, new DateOnly(1998, 11, 9), "Jim", "Male", "Tex", "Nursing" },
                { 15, new DateOnly(1997, 4, 23), "Ben", "Male", "Kid", "Business" },
                { 16, new DateOnly(2001, 7, 15), "Mia", "Female", "Chu", "Medicine" },
                { 17, new DateOnly(1996, 3, 11), "Ted", "Male", "Tao", "Computing" },
                { 18, new DateOnly(1994, 9, 27), "Amy", "Female", "Day", "Nursing" },
                { 19, new DateOnly(1995, 5, 22), "Ian", "Male", "Roy", "Nursing" },
                { 20, new DateOnly(2002, 6, 30), "Liz", "Female", "Kit", "Nursing" },
                { 21, new DateOnly(1997, 12, 10), "Mat", "Male", "Tan", "Medicine" },
                { 22, new DateOnly(1996, 7, 21), "Deb", "Female", "Roy", "Medicine" },
                { 23, new DateOnly(1998, 1, 9), "Ana", "Female", "Ray", "Mining" },
                { 24, new DateOnly(1995, 4, 25), "Lyn", "Female", "Poe", "Computing" },
                { 25, new DateOnly(2000, 9, 17), "Amy", "Female", "Raj", "Nursing" },
                { 26, new DateOnly(1999, 8, 20), "Kim", "Female", "Ash", "Mining" },
                { 27, new DateOnly(2001, 11, 4), "Bec", "Female", "Kid", "Nursing" },
                { 28, new DateOnly(1997, 3, 12), "Eva", "Female", "Fry", "Computing" },
                { 29, new DateOnly(1996, 5, 8), "Eli", "Male", "Lap", "Business" },
                { 30, new DateOnly(2001, 7, 14), "Sam", "Male", "Yim", "Nursing" },
                { 31, new DateOnly(1997, 5, 16), "Joe", "Male", "Hui", "Mining" },
                { 32, new DateOnly(1998, 8, 21), "Liz", "Female", "Jin", "Nursing" },
                { 33, new DateOnly(1996, 12, 10), "Ric", "Male", "Kuo", "Business" },
                { 34, new DateOnly(1999, 2, 14), "Pam", "Female", "Mak", "Computing" },
                { 35, new DateOnly(1994, 6, 28), "Cat", "Female", "Yao", "Medicine" },
                { 36, new DateOnly(1995, 9, 3), "Lou", "Male", "Zhu", "Mining" },
                { 37, new DateOnly(2000, 11, 22), "Tom", "Male", "Dag", "Business" },
                { 38, new DateOnly(1996, 2, 7), "Stu", "Male", "Day", "Business" },
                { 39, new DateOnly(1998, 3, 25), "Tom", "Male", "Gad", "Mining" },
                { 40, new DateOnly(1997, 10, 30), "Bob", "Male", "Bee", "Business" },
                { 41, new DateOnly(1995, 12, 19), "Jim", "Male", "Ots", "Business" },
                { 42, new DateOnly(2001, 4, 5), "Tom", "Male", "Mag", "Business" },
                { 43, new DateOnly(1999, 6, 17), "Hal", "Male", "Doe", "Mining" },
                { 44, new DateOnly(2002, 5, 9), "Roy", "Male", "Kim", "Mining" },
                { 45, new DateOnly(1993, 8, 27), "Vis", "Male", "Cox", "Nursing" },
                { 46, new DateOnly(1994, 9, 11), "Kay", "Female", "Aga", "Nursing" },
                { 47, new DateOnly(1995, 7, 29), "Reo", "Male", "Hui", "Nursing" },
                { 48, new DateOnly(2001, 12, 23), "Bob", "Male", "Roe", "Mining" },
                { 49, new DateOnly(1996, 11, 16), "Jay", "Male", "Eff", "Computing" },
                { 50, new DateOnly(1997, 5, 21), "Eva", "Female", "Chu", "Business" },
                { 51, new DateOnly(1997, 4, 18), "Lex", "Male", "Rae", "Nursing" },
                { 52, new DateOnly(1995, 9, 25), "Lin", "Female", "Dex", "Mining" },
                { 53, new DateOnly(1998, 11, 13), "Liz", "Female", "Dag", "Business" },
                { 54, new DateOnly(1999, 6, 4), "Ben", "Male", "Shy", "Computing" },
                { 55, new DateOnly(2000, 8, 27), "Rob", "Male", "Bos", "Nursing" },
                { 56, new DateOnly(1996, 7, 20), "Ali", "Female", "Mac", "Business" },
                { 57, new DateOnly(1994, 3, 15), "Edi", "Male", "Gee", "Computing" },
                { 58, new DateOnly(1997, 12, 9), "Eva", "Female", "Cao", "Mining" },
                { 59, new DateOnly(1995, 2, 21), "Jun", "Male", "Lam", "Computing" },
                { 60, new DateOnly(2001, 6, 30), "Eli", "Male", "Tao", "Computing" },
                { 61, new DateOnly(1998, 5, 17), "Ana", "Female", "Bay", "Computing" },
                { 62, new DateOnly(1996, 11, 23), "Gil", "Male", "Tal", "Mining" },
                { 63, new DateOnly(1999, 7, 28), "Wes", "Male", "Dey", "Nursing" },
                { 64, new DateOnly(2000, 9, 12), "Nea", "Female", "Tan", "Computing" },
                { 65, new DateOnly(1994, 10, 3), "Ava", "Female", "Day", "Nursing" },
                { 66, new DateOnly(1998, 4, 27), "Rie", "Female", "Ray", "Business" },
                { 67, new DateOnly(1995, 6, 22), "Ken", "Male", "Sim", "Nursing" },
                { 68, new DateOnly(1997, 11, 16), "Liz", "Female", "Kim", "Nursing" },
                { 69, new DateOnly(1996, 2, 10), "Max", "Male", "Fur", "Mining" },
                { 70, new DateOnly(2001, 8, 8), "Edi", "Male", "Kai", "Mining" },
                { 71, new DateOnly(1999, 3, 5), "Joe", "Male", "Sha", "Business" },
                { 72, new DateOnly(1997, 9, 29), "Gem", "Female", "Lin", "Nursing" },
                { 73, new DateOnly(1995, 12, 4), "Ama", "Female", "Kam", "Nursing" },
                { 74, new DateOnly(1998, 7, 14), "Zac", "Male", "Der", "Business" },
                { 75, new DateOnly(2000, 1, 23), "Liz", "Female", "Car", "Nursing" },
                { 76, new DateOnly(1996, 5, 19), "Kit", "Male", "Ngo", "Nursing" },
                { 77, new DateOnly(1997, 3, 31), "Tom", "Male", "Ren", "Computing" },
                { 78, new DateOnly(1994, 9, 10), "Kal", "Male", "Hon", "Nursing" },
                { 79, new DateOnly(2002, 4, 2), "Avi", "Male", "Gil", "Business" },
                { 80, new DateOnly(1995, 11, 25), "Ada", "Female", "Dao", "Business" },
                { 81, new DateOnly(1999, 12, 8), "Eva", "Female", "Kim", "Mining" },
                { 82, new DateOnly(1997, 7, 30), "Amy", "Female", "Kam", "Computing" },
                { 83, new DateOnly(1996, 3, 11), "Noa", "Male", "Sim", "Business" },
                { 84, new DateOnly(1998, 5, 21), "Ben", "Male", "Kai", "Computing" },
                { 85, new DateOnly(2000, 6, 18), "Mae", "Female", "Car", "Business" },
                { 86, new DateOnly(1994, 8, 5), "Mae", "Female", "Der", "Mining" },
                { 87, new DateOnly(2001, 2, 12), "Lee", "Male", "Hon", "Business" },
                { 88, new DateOnly(1997, 9, 17), "Gus", "Male", "Lin", "Business" },
                { 89, new DateOnly(1995, 4, 28), "Ava", "Female", "Bay", "Nursing" },
                { 90, new DateOnly(2002, 7, 20), "Ari", "Male", "Sim", "Mining" },
                { 91, new DateOnly(1996, 10, 9), "Kai", "Male", "Lee", "Business" },
                { 92, new DateOnly(1999, 5, 31), "Ali", "Female", "Doe", "Business" },
                { 93, new DateOnly(1994, 12, 21), "Ivy", "Female", "Kim", "Computing" },
                { 94, new DateOnly(1998, 3, 7), "Mia", "Female", "Sun", "Nursing" },
                { 95, new DateOnly(1996, 2, 14), "Lia", "Female", "Fox", "Mining" },
                { 96, new DateOnly(1997, 6, 23), "Ian", "Male", "Day", "Business" },
                { 97, new DateOnly(1999, 8, 29), "Bra", "Male", "Tan", "Computing" },
                { 98, new DateOnly(2001, 5, 10), "Eli", "Male", "Chu", "Business" },
                { 99, new DateOnly(1995, 11, 8), "Max", "Male", "Cox", "Nursing" },
                { 100, new DateOnly(1994, 9, 4), "Ann", "Female", "Kuo", "Business" },
                { 101, new DateOnly(1996, 3, 15), "Liv", "Female", "Kim", "Computing" },
                { 102, new DateOnly(1998, 12, 27), "Jay", "Male", "Tan", "Mining" },
                { 103, new DateOnly(1999, 7, 3), "Ace", "Male", "Sun", "Nursing" },
                { 104, new DateOnly(2002, 1, 9), "Kit", "Male", "Doe", "Business" },
                { 105, new DateOnly(1995, 4, 11), "Kim", "Female", "Kay", "Nursing" },
                { 106, new DateOnly(1997, 6, 26), "Lyn", "Female", "Bar", "Business" },
                { 107, new DateOnly(1996, 8, 22), "Tae", "Male", "Sae", "Computing" },
                { 108, new DateOnly(1998, 12, 2), "Pri", "Female", "Day", "Nursing" },
                { 109, new DateOnly(1989, 4, 7), "Naz", "Female", "Rai", "Nursing" },
                { 110, new DateOnly(1999, 6, 21), "Jan", "Female", "Ojo", "Business" },
                { 111, new DateOnly(2002, 7, 15), "Mac", "Male", "Mah", "Computing" },
                { 112, new DateOnly(2004, 9, 19), "Tim", "Male", "Maw", "Nursing" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Students");
    }
}
