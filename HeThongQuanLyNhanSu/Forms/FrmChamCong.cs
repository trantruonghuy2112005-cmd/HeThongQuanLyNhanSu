using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HeThongQuanLyNhanSu.Context;
using HeThongQuanLyNhanSu.Models;

namespace HeThongQuanLyNhanSu.Forms
{
	public partial class FrmChamCong : Form
	{
		private Label lblClock;
		private TextBox txtNhanVienId;
		private Button btnCheckIn, btnCheckOut;
		private DataGridView dgvHistory;
		private System.Windows.Forms.Timer timer;

		public FrmChamCong()
		{
			// --- Thiết lập Form ---
			Text = "Hệ Thống Chấm Công Điện Tử";
			Width = 700; Height = 600;
			StartPosition = FormStartPosition.CenterScreen;
			this.FormBorderStyle = FormBorderStyle.FixedSingle;
			this.MaximizeBox = false;

			InitializeComponents();
			StartClock();

			// THÊM DÒNG NÀY: Để vừa mở lên là thấy ngay lịch sử chấm công
			LoadHistory();
		}

		private void InitializeComponents()
		{
			// 1. Đồng hồ thời gian thực
			lblClock = new Label
			{
				Location = new Point(0, 20),
				Size = new Size(700, 50),
				TextAlign = ContentAlignment.MiddleCenter,
				Font = new Font("Segoe UI", 24F, FontStyle.Bold),
				ForeColor = Color.DarkBlue
			};
			this.Controls.Add(lblClock);

			// 2. Khu vực nhập Mã Nhân Viên
			Label lblLabelId = new Label
			{
				Text = "MÃ NHÂN VIÊN:",
				Location = new Point(80, 100), // Chỉnh lại X và Y để khớp dòng với TextBox
				AutoSize = true,
				Font = new Font("Segoe UI", 12F, FontStyle.Bold)
			};
			this.Controls.Add(lblLabelId);

			txtNhanVienId = new TextBox
			{
				// Dùng lblLabelId.Right + 10 để TextBox luôn nằm cách Label 10 đơn vị, không bao giờ đè lên nhau
				Location = new Point(250, 98),
				Width = 250, // Cho TextBox dài ra một chút cho dễ nhập
				Font = new Font("Segoe UI", 12F)
			};
			this.Controls.Add(txtNhanVienId);

			// 3. Nút bấm hình chữ nhật bự
			int btnWidth = 200;
			int btnHeight = 60;

			btnCheckIn = new Button
			{
				Text = "CHECK-IN (VÀO)",
				Location = new Point(120, 160),
				Width = btnWidth,
				Height = btnHeight,
				BackColor = Color.ForestGreen,
				ForeColor = Color.White,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Segoe UI", 12F, FontStyle.Bold)
			};
			btnCheckIn.Click += (s, e) => XuLyChamCong(true);

			btnCheckOut = new Button
			{
				Text = "CHECK-OUT (RA)",
				Location = new Point(380, 160),
				Width = btnWidth,
				Height = btnHeight,
				BackColor = Color.Crimson,
				ForeColor = Color.White,
				FlatStyle = FlatStyle.Flat,
				Font = new Font("Segoe UI", 12F, FontStyle.Bold)
			};
			btnCheckOut.Click += (s, e) => XuLyChamCong(false);

			this.Controls.Add(btnCheckIn);
			this.Controls.Add(btnCheckOut);

			// 4. Bảng lịch sử hôm nay
			Label lblHistory = new Label { Text = "Lịch sử chấm công gần đây:", Location = new Point(50, 250), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Italic) };
			this.Controls.Add(lblHistory);

			dgvHistory = new DataGridView
			{
				Location = new Point(50, 280),
				Width = 600,
				Height = 250,
				AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
				ReadOnly = true,
				SelectionMode = DataGridViewSelectionMode.FullRowSelect,
				BackgroundColor = Color.White
			};
			this.Controls.Add(dgvHistory);
		}

		private void StartClock()
		{
			timer = new System.Windows.Forms.Timer { Interval = 1000 };
			timer.Tick += (s, e) => {
				lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
			};
			timer.Start();
		}

		private void XuLyChamCong(bool isCheckIn)
		{
			if (!int.TryParse(txtNhanVienId.Text, out int nvId))
			{
				MessageBox.Show("Vui lòng nhập Mã Nhân viên hợp lệ (số)!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			try
			{
				using var db = new HrContext();
				var today = DateTime.Today;

				// Kiểm tra sự tồn tại của nhân viên
				var nhanVienExists = db.DanhSachQuanLyNhanVien.Any(n => n.NhanVienId == nvId);
				if (!nhanVienExists)
				{
					MessageBox.Show("Mã nhân viên không tồn tại trong hệ thống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				var record = db.DanhSachChamCong.FirstOrDefault(c => c.NhanVienId == nvId && c.Ngay == today);

				if (isCheckIn)
				{
					if (record != null && record.GioVao.HasValue)
					{
						MessageBox.Show("Bạn đã chấm công vào ngày hôm nay rồi!", "Thông báo");
						return;
					}
					if (record == null)
					{
						db.DanhSachChamCong.Add(new ChamCong { NhanVienId = nvId, Ngay = today, GioVao = DateTime.Now.TimeOfDay });
					}
					else
					{
						record.GioVao = DateTime.Now.TimeOfDay;
					}
					MessageBox.Show($"Chào mừng NV {nvId}! Đã vào lúc {DateTime.Now:HH:mm:ss}");
				}
				else // Check-out
				{
					if (record == null || !record.GioVao.HasValue)
					{
						MessageBox.Show("Bạn chưa chấm công vào, không thể chấm công ra!", "Lỗi");
						return;
					}
					if (record.GioRa.HasValue)
					{
						MessageBox.Show("Bạn đã chấm công ra ngày hôm nay rồi!", "Thông báo");
						return;
					}
					record.GioRa = DateTime.Now.TimeOfDay;
					MessageBox.Show($"Tạm biệt NV {nvId}! Đã ra lúc {DateTime.Now:HH:mm:ss}");
				}

				db.SaveChanges();
				LoadHistory(); // Cập nhật lại bảng sau khi lưu
				txtNhanVienId.Clear();
				txtNhanVienId.Focus();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi hệ thống: " + ex.Message);
			}
		}

		private void LoadHistory()
		{
			try
			{
				using var db = new HrContext();
				// Lấy 20 bản ghi mới nhất để hiển thị
				var history = db.DanhSachChamCong
					.OrderByDescending(c => c.Ngay)
					.ThenByDescending(c => c.GioVao)
					.Take(20)
					.ToList();
				dgvHistory.DataSource = history;
			}
			catch { /* Bỏ qua nếu db chưa sẵn sàng */ }
		}
	}
}