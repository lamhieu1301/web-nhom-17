using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DienThoaiStore.Migrations
{
    /// <inheritdoc />
    public partial class AddSupportQuestion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.AddColumn<decimal>(
            //    name: "DiscountAmount",
            //    table: "Orders",
            //    type: "decimal(18,2)",
            //    nullable: true);

            //migrationBuilder.AddColumn<int>(
            //    name: "VoucherID",
            //    table: "Orders",
            //    type: "int",
            //    nullable: true);

            migrationBuilder.CreateTable(
                name: "SupportQuestions",
                columns: table => new
                {
                    QuestionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Answer = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AnsweredAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupportQuestions", x => x.QuestionID);
                    table.ForeignKey(
                        name: "FK_SupportQuestions_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            //migrationBuilder.CreateIndex(
            //    name: "IX_Orders_VoucherID",
            //    table: "Orders",
            //    column: "VoucherID");

            migrationBuilder.CreateIndex(
                name: "IX_SupportQuestions_UserID",
                table: "SupportQuestions",
                column: "UserID");

            //migrationBuilder.AddForeignKey(
            //    name: "FK_Orders_Vouchers_VoucherID",
            //    table: "Orders",
            //    column: "VoucherID",
            //    principalTable: "Vouchers",
            //    principalColumn: "VoucherID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Vouchers_VoucherID",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "SupportQuestions");

            migrationBuilder.DropIndex(
                name: "IX_Orders_VoucherID",
                table: "Orders");

            //migrationBuilder.DropColumn(
            //    name: "DiscountAmount",
            //    table: "Orders");

            //migrationBuilder.DropColumn(
            //    name: "VoucherID",
            //    table: "Orders");
        }
    }
}
