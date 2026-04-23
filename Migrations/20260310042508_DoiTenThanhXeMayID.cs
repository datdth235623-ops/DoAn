using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QuanLyBanXeMay.Migrations
{
    /// <inheritdoc />
    public partial class DoiTenThanhXeMayID : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SanPhamID",
                table: "HoaDon_ChiTiet");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SanPhamID",
                table: "HoaDon_ChiTiet",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
