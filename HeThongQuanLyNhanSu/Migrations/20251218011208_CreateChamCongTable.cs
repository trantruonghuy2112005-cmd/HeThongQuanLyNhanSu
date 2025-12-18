using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HeThongQuanLyNhanSu.Migrations
{
    /// <inheritdoc />
    public partial class CreateChamCongTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ChamCongs",
                table: "ChamCongs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BangLuongs",
                table: "BangLuongs");

            migrationBuilder.RenameTable(
                name: "ChamCongs",
                newName: "ChamCong");

            migrationBuilder.RenameTable(
                name: "BangLuongs",
                newName: "BangLuong");

            migrationBuilder.RenameColumn(
                name: "NgayLam",
                table: "ChamCong",
                newName: "Ngay");

            migrationBuilder.RenameColumn(
                name: "ChamCongId",
                table: "ChamCong",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "TongLuong",
                table: "BangLuong",
                newName: "LuongThucLanh");

            migrationBuilder.RenameColumn(
                name: "BangLuongId",
                table: "BangLuong",
                newName: "SoNgayCong");

            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "ChamCong",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<TimeSpan>(
                name: "GioRa",
                table: "ChamCong",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "GioVao",
                table: "ChamCong",
                type: "time",
                nullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "SoNgayCong",
                table: "BangLuong",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<int>(
                name: "Id",
                table: "BangLuong",
                type: "int",
                nullable: false,
                defaultValue: 0)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddColumn<string>(
                name: "GhiChu",
                table: "BangLuong",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayTinh",
                table: "BangLuong",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChamCong",
                table: "ChamCong",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BangLuong",
                table: "BangLuong",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_ChamCong",
                table: "ChamCong");

            migrationBuilder.DropPrimaryKey(
                name: "PK_BangLuong",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "ChamCong");

            migrationBuilder.DropColumn(
                name: "GioRa",
                table: "ChamCong");

            migrationBuilder.DropColumn(
                name: "GioVao",
                table: "ChamCong");

            migrationBuilder.DropColumn(
                name: "Id",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "GhiChu",
                table: "BangLuong");

            migrationBuilder.DropColumn(
                name: "NgayTinh",
                table: "BangLuong");

            migrationBuilder.RenameTable(
                name: "ChamCong",
                newName: "ChamCongs");

            migrationBuilder.RenameTable(
                name: "BangLuong",
                newName: "BangLuongs");

            migrationBuilder.RenameColumn(
                name: "Ngay",
                table: "ChamCongs",
                newName: "NgayLam");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "ChamCongs",
                newName: "ChamCongId");

            migrationBuilder.RenameColumn(
                name: "SoNgayCong",
                table: "BangLuongs",
                newName: "BangLuongId");

            migrationBuilder.RenameColumn(
                name: "LuongThucLanh",
                table: "BangLuongs",
                newName: "TongLuong");

            migrationBuilder.AlterColumn<int>(
                name: "BangLuongId",
                table: "BangLuongs",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ChamCongs",
                table: "ChamCongs",
                column: "ChamCongId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_BangLuongs",
                table: "BangLuongs",
                column: "BangLuongId");
        }
    }
}
