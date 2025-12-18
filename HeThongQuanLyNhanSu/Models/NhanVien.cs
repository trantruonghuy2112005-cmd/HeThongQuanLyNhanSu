using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeThongQuanLyNhanSu.Models
{
	public class NhanVien
	{
		public int NhanVienId { get; set; }
		public string HoTen { get; set; }
		public string ChucVu { get; set; }
		public decimal LuongCoBan { get; set; }
		public decimal PhuCap { get; set; }
	}
}
