using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HeThongQuanLyNhanSu.Context;
using HeThongQuanLyNhanSu.Models;

namespace HeThongQuanLyNhanSu.Forms
{
	public partial class FrmQuanLyNhanVien : Form
	{
		private TextBox txtHoTen, txtLuongCB, txtPhuCap;
		private ComboBox cboChucVu;
		private DataGridView dgvNhanVien;
		private Button btnThem, btnSua, btnXoa, btnChamCong;

		public FrmQuanLyNhanVien()
		{
			Text = "Quản Lý Nhân Viên - Hệ Thống Nhân Sự";
			Width = 950; // Tăng thêm một chút để đủ chỗ cho 4 nút bự
			Height = 650;
			StartPosition = FormStartPosition.CenterScreen;
			Font = new Font("Segoe UI", 10F);

			InitializeCustomControls();
			LoadData();
		}

		private void InitializeCustomControls()
		{
			// --- Cụm nhập liệu ---
			AddLabel("Họ và tên:", 30, 30);
			txtHoTen = AddTextBox(150, 30, 250);

			AddLabel("Chức vụ:", 450, 30);
			cboChucVu = new ComboBox { Location = new Point(550, 30), Width = 250, DropDownStyle = ComboBoxStyle.DropDownList };
			cboChucVu.Items.AddRange(new string[] { "Giám đốc", "Trưởng phòng", "Kế toán", "Nhân viên", "Bảo vệ" });
			cboChucVu.SelectedIndex = 0;
			this.Controls.Add(cboChucVu);

			AddLabel("Lương CB:", 30, 80);
			txtLuongCB = AddTextBox(150, 80, 250);

			AddLabel("Phụ cấp:", 450, 80);
			txtPhuCap = AddTextBox(550, 80, 250);

			// --- DataGridView ---
			dgvNhanVien = new DataGridView
			{
				Location = new Point(30, 150),
				Width = 870,
				Height = 320,
				AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
				SelectionMode = DataGridViewSelectionMode.FullRowSelect,
				ReadOnly = true,
				BackgroundColor = Color.White
			};
			dgvNhanVien.CellClick += dgvNhanVien_CellClick;
			this.Controls.Add(dgvNhanVien);

			// --- Cụm Button hàng dưới cùng ---
			int btnY = 510;
			int btnWidth = 170;
			int btnHeight = 55;

			btnThem = CreateButton("THÊM MỚI", 30, btnY, btnWidth, btnHeight, Color.ForestGreen);
			btnSua = CreateButton("CẬP NHẬT", 215, btnY, btnWidth, btnHeight, Color.DodgerBlue);
			btnXoa = CreateButton("XÓA NHÂN VIÊN", 400, btnY, btnWidth, btnHeight, Color.Crimson);

			// Nút Chấm Công mới cho Admin
			btnChamCong = CreateButton("XEM CHẤM CÔNG", 585, btnY, btnWidth + 40, btnHeight, Color.DarkOrange);

			btnThem.Click += btnThem_Click;
			btnSua.Click += btnSua_Click;
			btnXoa.Click += btnXoa_Click;
			btnChamCong.Click += (s, e) => { new FrmChamCong().ShowDialog(); };

			this.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnChamCong });
		}

		private void AddLabel(string text, int x, int y)
		{
			this.Controls.Add(new Label { Text = text, Location = new Point(x, y), AutoSize = true });
		}

		private TextBox AddTextBox(int x, int y, int width)
		{
			TextBox tb = new TextBox { Location = new Point(x, y), Width = width };
			this.Controls.Add(tb);
			return tb;
		}

		private Button CreateButton(string text, int x, int y, int w, int h, Color color)
		{
			return new Button
			{
				Text = text,
				Location = new Point(x, y),
				Width = w,
				Height = h,
				BackColor = color,
				ForeColor = Color.White,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Segoe UI", 10F, FontStyle.Bold)
			};
		}

		private void LoadData()
		{
			try
			{
				using var db = new HrContext();
				dgvNhanVien.DataSource = db.DanhSachQuanLyNhanVien.ToList();
			}
			catch (Exception ex) { MessageBox.Show("Lỗi kết nối: " + ex.Message); }
		}

		private void btnThem_Click(object sender, EventArgs e)
		{
			try
			{
				using var db = new HrContext();
				var nv = new QuanLyNhanVien
				{
					HoTen = txtHoTen.Text,
					ChucVu = cboChucVu.Text,
					LuongCoBan = decimal.Parse(txtLuongCB.Text),
					PhuCap = decimal.Parse(txtPhuCap.Text)
				};
				db.DanhSachQuanLyNhanVien.Add(nv);
				db.SaveChanges();
				LoadData();
				MessageBox.Show("Thêm thành công!");
			}
			catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			if (dgvNhanVien.CurrentRow == null) return;
			int id = (int)dgvNhanVien.CurrentRow.Cells["NhanVienId"].Value;
			using var db = new HrContext();
			var nv = db.DanhSachQuanLyNhanVien.Find(id);
			if (nv != null)
			{
				nv.HoTen = txtHoTen.Text;
				nv.ChucVu = cboChucVu.Text;
				nv.LuongCoBan = decimal.Parse(txtLuongCB.Text);
				nv.PhuCap = decimal.Parse(txtPhuCap.Text);
				db.SaveChanges();
				LoadData();
				MessageBox.Show("Cập nhật thành công!");
			}
		}

		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (dgvNhanVien.CurrentRow == null) return;
			if (MessageBox.Show("Xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				int id = (int)dgvNhanVien.CurrentRow.Cells["NhanVienId"].Value;
				using var db = new HrContext();
				var nv = db.DanhSachQuanLyNhanVien.Find(id);
				if (nv != null)
				{
					db.DanhSachQuanLyNhanVien.Remove(nv);
					db.SaveChanges();
					LoadData();
				}
			}
		}

		private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex >= 0)
			{ // Kiểm tra để không lỗi khi bấm vào tiêu đề cột
				DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
				txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
				cboChucVu.Text = row.Cells["ChucVu"].Value?.ToString();
				txtLuongCB.Text = row.Cells["LuongCoBan"].Value?.ToString();
				txtPhuCap.Text = row.Cells["PhuCap"].Value?.ToString();
			}
		}
	}
}