using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeThongQuanLyNhanSu.Models
{
	public class User
	{
		public int UserId { get; set; }
		public string TenDangNhap { get; set; }
		public string MatKhau { get; set; }
		public bool IsAdmin { get; set; }
	}
}
