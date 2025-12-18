using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HeThongQuanLyNhanSu.Models
// CHÚ Ý: Đảm bảo namespace này khớp với project của bạn (Ví dụ: HeThongQuanLyNhanSu.Models)
{
	// Ánh xạ lớp này tới bảng có tên là 'QuanLyNhanVien' trong CSDL
	[Table("QuanLyNhanVien")]
	public class QuanLyNhanVien
	{
		// Khóa chính (Primary Key) - Bắt buộc phải có trong Entity
		[Key]
		public int NhanVienId { get; set; }

		// Thông tin cơ bản
		public string HoTen { get; set; }
		public string ChucVu { get; set; }

		// Thông tin lương (Nên dùng decimal cho tiền tệ để đảm bảo độ chính xác)
		public decimal LuongCoBan { get; set; }
		public decimal PhuCap { get; set; }

		// Tùy chọn: Thêm một thuộc tính để lưu trữ ngày tạo/cập nhật bản ghi
		public DateTime NgayCapNhat { get; set; } = DateTime.Now;
	}
}