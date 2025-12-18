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

namespace HeThongQuanLyNhanSu.Forms
{
    public partial class FrmInLuong : Form
    {
		DataGridView dgv = new DataGridView();

		public FrmInLuong()
		{
			Text = "Bảng lương";
			dgv.Dock = DockStyle.Fill;
			Controls.Add(dgv);
			LoadData();
		}

		void LoadData()
		{
			using var db = new HrContext();
			dgv.DataSource =
				(from l in db.DanhSachBangLuong
				 join n in db.NhanViens on l.NhanVienId equals n.NhanVienId
				 select new
				 {
					 n.HoTen,
					 l.Thang,
					 l.Nam,
					 l.LuongThucLanh
				 }).ToList();
		}
	}
}
