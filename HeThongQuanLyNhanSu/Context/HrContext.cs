using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using HeThongQuanLyNhanSu.Models;

namespace HeThongQuanLyNhanSu.Context
{
	public class HrContext : DbContext
	{
		public DbSet<User> Users { get; set; }
		public DbSet<NhanVien> NhanViens { get; set; }
		public DbSet<BangLuong> DanhSachBangLuong { get; set; }
		public DbSet<ChamCong> DanhSachChamCong { get; set; }
		public DbSet<QuanLyNhanVien> DanhSachQuanLyNhanVien { get; set; }
		

		protected override void OnConfiguring(DbContextOptionsBuilder options)
		{
			var conn = ConfigurationManager.ConnectionStrings["HRMConnection"].ConnectionString;
			options.UseSqlServer(conn);
		}
	}
}
