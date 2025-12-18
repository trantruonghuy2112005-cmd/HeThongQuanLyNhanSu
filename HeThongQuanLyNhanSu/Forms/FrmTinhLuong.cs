using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using HeThongQuanLyNhanSu.Context;
using HeThongQuanLyNhanSu.Models;

namespace HeThongQuanLyNhanSu.Forms
{
    public partial class FrmTinhLuong : Form
    {
		Button btnTinh = new Button();

		public FrmTinhLuong()
		{
			Text = "Tính lương";
			btnTinh.Text = "Tính lương tháng này";
			btnTinh.Dock = DockStyle.Fill;
			btnTinh.Click += TinhLuong;
			Controls.Add(btnTinh);
		}

		void TinhLuong(object s, EventArgs e)
		{
			int thang = DateTime.Now.Month;
			int nam = DateTime.Now.Year;

			using var db = new HrContext();
			foreach (var nv in db.NhanViens)
			{
				int ngayLam = db.DanhSachChamCong
					.Count(x => x.NhanVienId == nv.NhanVienId &&
								x.Ngay.Month == thang &&
								x.Ngay.Year == nam);

				int ngayNghi = 26 - ngayLam;
				decimal tong =
					nv.LuongCoBan + nv.PhuCap - ngayNghi * 200000;

				db.DanhSachBangLuong.Add(new BangLuong
				{
					NhanVienId = nv.NhanVienId,
					Thang = thang,
					Nam = nam,
					LuongThucLanh = tong
				});
			}
			db.SaveChanges();
			MessageBox.Show("Đã tính lương");
		}
	}
}
