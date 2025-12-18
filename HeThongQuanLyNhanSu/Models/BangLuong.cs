using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeThongQuanLyNhanSu.Models
{
	[Table("BangLuong")]
	public class BangLuong
	{
		[Key]
		public int Id { get; set; }

		// Liên kết với NhanVienId (Kiểu int giống bên QuanLyNhanVien)
		public int NhanVienId { get; set; }

		public int Thang { get; set; }
		public int Nam { get; set; }

		// Sử dụng decimal để tính toán tiền lương cho khớp với QuanLyNhanVien
		public decimal LuongThucLanh { get; set; }

		public int SoNgayCong { get; set; }

		public DateTime NgayTinh { get; set; } = DateTime.Now;

		// Cho phép null nếu chưa có ghi chú
		public string GhiChu { get; set; }
	}
}