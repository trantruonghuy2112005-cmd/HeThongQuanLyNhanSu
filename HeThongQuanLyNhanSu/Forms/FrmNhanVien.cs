using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HeThongQuanLyNhanSu.Context;
using HeThongQuanLyNhanSu.Models;

namespace HeThongQuanLyNhanSu.Forms
{
	public partial class FrmNhanVien : Form
	{
		private DataGridView dgvXem;
		private Label lblWelcome;
		private Button btnChamCong, btnDangXuat;

		public FrmNhanVien()
		{
			// --- Thiết lập Form ---
			Text = "Hệ Thống Nhân Viên - Thông Tin & Chấm Công";
			Width = 850;
			Height = 600;
			StartPosition = FormStartPosition.CenterScreen;
			Font = new Font("Segoe UI", 10F);
			BackColor = Color.WhiteSmoke;

			InitializeCustomComponents();
			LoadDataNhanVien();
		}

		private void InitializeCustomComponents()
		{
			// 1. Tiêu đề chính
			lblWelcome = new Label
			{
				Text = "BẢNG QUẢN LÝ THÔNG TIN CÁ NHÂN",
				Location = new Point(20, 30),
				AutoSize = true,
				Font = new Font("Segoe UI", 16F, FontStyle.Bold),
				ForeColor = Color.DarkSlateBlue
			};

			// 2. Bảng hiển thị thông tin (Chỉ xem)
			dgvXem = new DataGridView
			{
				Location = new Point(20, 100),
				Width = 790,
				Height = 320,
				ReadOnly = true,
				BackgroundColor = Color.White,
				BorderStyle = BorderStyle.None,
				SelectionMode = DataGridViewSelectionMode.FullRowSelect,
				AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
				AllowUserToAddRows = false
			};
			// Làm đẹp bảng một chút
			dgvXem.EnableHeadersVisualStyles = false;
			dgvXem.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
			dgvXem.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
			dgvXem.ColumnHeadersHeight = 40;

			// 3. Nút CHẤM CÔNG (Hình chữ nhật bự, màu nổi bật)
			btnChamCong = new Button
			{
				Text = "CHẤM CÔNG NGAY",
				Size = new Size(220, 60),
				Location = new Point(315, 450),
				BackColor = Color.OrangeRed,
				ForeColor = Color.White,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Segoe UI", 13F, FontStyle.Bold),
				Cursor = Cursors.Hand
			};
			btnChamCong.FlatAppearance.BorderSize = 0;
			btnChamCong.Click += (s, e) => {
				FrmChamCong frm = new FrmChamCong();
				frm.ShowDialog();
				// Sau khi chấm công xong có thể load lại lịch sử nếu cần
			};

			// 4. Nút ĐĂNG XUẤT (Góc trên bên phải)
			btnDangXuat = new Button
			{
				Text = "Đăng xuất",
				Size = new Size(100, 35),
				Location = new Point(710, 30),
				BackColor = Color.LightGray,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Segoe UI", 9F, FontStyle.Bold)
			};
			btnDangXuat.Click += (s, e) => {
				this.Close(); // Đóng form để quay lại FrmDangNhap
			};

			// Thêm các Controls vào Form
			this.Controls.AddRange(new Control[] { lblWelcome, dgvXem, btnChamCong, btnDangXuat });
		}

		private void LoadDataNhanVien()
		{
			try
			{
				using (var db = new HrContext())
				{
					// Lấy danh sách nhân viên để hiển thị thông tin cơ bản
					// (Trong thực tế bạn nên filter theo ID nhân viên đang đăng nhập)
					var data = db.DanhSachQuanLyNhanVien
								 .Select(n => new {
									 Mã = n.NhanVienId,
									 Họ_Tên = n.HoTen,
									 Chức_Vụ = n.ChucVu,
									 Lương_CB = n.LuongCoBan,
									 Phụ_Cấp = n.PhuCap
								 }).ToList();

					dgvXem.DataSource = data;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Thông báo");
			}
		}
	}
}