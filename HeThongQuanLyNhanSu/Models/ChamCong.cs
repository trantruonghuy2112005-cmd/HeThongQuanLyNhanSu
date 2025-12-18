using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HeThongQuanLyNhanSu.Models
{
	// Ánh xạ lớp này tới bảng 'ChamCong' trong CSDL
	[Table("ChamCong")]
	public class ChamCong
	{
		// Khóa chính của bảng chấm công (Tự động tăng)
		[Key]
		public int Id { get; set; }

		// Liên kết với NhanVienId của bảng QuanLyNhanVien
		// Kiểu dữ liệu 'int' phải khớp hoàn toàn với bên QuanLyNhanVien
		public int NhanVienId { get; set; }

		// Ngày chấm công (Lưu ngày/tháng/năm)
		public DateTime Ngay { get; set; }

		// Giờ vào (Sử dụng TimeSpan? để có thể để trống nếu chưa check-in)
		public TimeSpan? GioVao { get; set; }

		// Giờ ra (Sử dụng TimeSpan? để có thể để trống nếu chưa check-out)
		public TimeSpan? GioRa { get; set; }

		// Ghi chú thêm (Ví dụ: Đi muộn, Về sớm, Nghỉ phép...)
		public string GhiChu { get; set; }
	}


}
