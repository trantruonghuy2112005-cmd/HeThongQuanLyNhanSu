using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using HeThongQuanLyNhanSu.Context;

namespace HeThongQuanLyNhanSu.Forms
{
	public partial class FrmDangNhap : Form
	{
		// Khai báo các biến thành viên
		private TextBox txtUser;
		private TextBox txtPass;
		private Button btnLogin;
		private Button btnCancel;

		private RadioButton rbEmployee;
		private RadioButton rbAdmin;

		public FrmDangNhap()
		{
			// Khởi tạo các thành phần thiết kế tự động nếu có file Designer.cs
			// Nếu đây là constructor duy nhất, bạn nên gọi InitializeComponent(); nếu dùng designer
			// Tuy nhiên, vì bạn tạo form thủ công, chúng ta sẽ bỏ qua InitializeComponent()

			// Thiết lập Form (Đã tăng kích thước)
			Text = "Đăng nhập Hệ thống";
			Width = 500;
			Height = 350;
			StartPosition = FormStartPosition.CenterScreen; // Căn giữa màn hình
			this.FormBorderStyle = FormBorderStyle.FixedSingle; // Không cho phép thay đổi kích thước
			this.MaximizeBox = false; // Tắt nút maximize

			// --- 1. Label và TextBox Tài khoản ---
			Label lblUser = new Label();
			lblUser.Text = "Tài khoản:";
			lblUser.Location = new Point(50, 50);
			lblUser.AutoSize = true;
			lblUser.Font = new Font("Segoe UI", 10F);
			this.Controls.Add(lblUser);

			txtUser = new TextBox();
			txtUser.Location = new Point(150, 50);
			txtUser.Width = 300;
			this.Controls.Add(txtUser);

			// --- 2. Label và TextBox Mật khẩu ---
			Label lblPass = new Label();
			lblPass.Text = "Mật khẩu:";
			lblPass.Location = new Point(50, 90);
			lblPass.AutoSize = true;
			lblPass.Font = new Font("Segoe UI", 10F);
			this.Controls.Add(lblPass);

			txtPass = new TextBox();
			txtPass.Location = new Point(150, 90);
			txtPass.Width = 300;
			txtPass.UseSystemPasswordChar = true; // Ẩn mật khẩu
			this.Controls.Add(txtPass);

			// --- 3. Label và Radio Buttons Phân biệt Vai trò ---
			Label lblRole = new Label();
			lblRole.Text = "Vai trò:";
			lblRole.Location = new Point(50, 130);
			lblRole.AutoSize = true;
			lblRole.Font = new Font("Segoe UI", 10F);
			this.Controls.Add(lblRole);

			rbEmployee = new RadioButton();
			rbEmployee.Text = "Nhân viên";
			rbEmployee.Location = new Point(150, 130);
			rbEmployee.AutoSize = true;
			rbEmployee.Checked = true; // Mặc định là Nhân viên
			rbEmployee.Font = new Font("Segoe UI", 10F);
			this.Controls.Add(rbEmployee);

			rbAdmin = new RadioButton();
			rbAdmin.Text = "Quản trị (Admin)";
			rbAdmin.Location = new Point(280, 130); // Đặt bên cạnh Nhân viên
			rbAdmin.AutoSize = true;
			rbAdmin.Font = new Font("Segoe UI", 10F);
			this.Controls.Add(rbAdmin);

			// --- 4. Nút Đăng nhập (Primary Action) ---
			btnLogin = new Button();
			btnLogin.Text = "Đăng nhập";
			btnLogin.Location = new Point(150, 190);
			btnLogin.Width = 300;
			btnLogin.Height = 35;

			// Thiết lập thẩm mỹ cho nút chính
			btnLogin.BackColor = Color.DodgerBlue;
			btnLogin.ForeColor = Color.White;
			btnLogin.FlatStyle = FlatStyle.Flat;
			btnLogin.FlatAppearance.BorderSize = 0;
			btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
			this.Controls.Add(btnLogin);

			// --- 5. Nút Hủy/Thoát (Secondary Action) ---
			btnCancel = new Button();
			btnCancel.Text = "Thoát";
			btnCancel.Location = new Point(150, 235);
			btnCancel.Width = 300;
			btnCancel.Height = 35;

			// Thiết lập thẩm mỹ cho nút phụ
			btnCancel.BackColor = Color.WhiteSmoke;
			btnCancel.ForeColor = Color.Black;
			btnCancel.FlatStyle = FlatStyle.Flat;
			btnCancel.FlatAppearance.BorderSize = 1;
			btnCancel.FlatAppearance.BorderColor = Color.Gray;
			btnCancel.Font = new Font("Segoe UI", 11F);
			this.Controls.Add(btnCancel);

			// --- 6. Liên kết Sự kiện và Phím tắt ---
			btnLogin.Click += DangNhap;
			btnCancel.Click += ThoatUngDung;

			this.AcceptButton = btnLogin; // Nhấn Enter kích hoạt Đăng nhập
			this.CancelButton = btnCancel; // Nhấn Esc kích hoạt Thoát
		}

		// --- HÀM XỬ LÝ SỰ KIỆN ---

		void DangNhap(object s, EventArgs e)
		{
			// Kiểm tra dữ liệu đầu vào
			if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ Tài khoản và Mật khẩu.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				// Khởi tạo DbContext (đảm bảo chuỗi kết nối trong App.config là chính xác)
				using var db = new HrContext();

				// Xác định vai trò mà người dùng đang cố gắng đăng nhập
				bool isUserTryingAsAdmin = rbAdmin.Checked;

				// Truy vấn CSDL, kiểm tra Tài khoản, Mật khẩu và Vai trò (IsAdmin)
				// *** YÊU CẦU: Entity User phải có thuộc tính bool tên là IsAdmin
				var u = db.Users.FirstOrDefault(x =>
					x.TenDangNhap == txtUser.Text &&
					x.MatKhau == txtPass.Text &&
					x.IsAdmin == isUserTryingAsAdmin);

				if (u == null)
				{
					MessageBox.Show("Sai tài khoản, mật khẩu hoặc vai trò đăng nhập không đúng.", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
				else
				{
					MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					this.Hide();

					if (u.IsAdmin)
					{
						// Mở Form Quản lý Nhân viên (Admin)
						FrmQuanLyNhanVien adminManagerForm = new FrmQuanLyNhanVien();
						adminManagerForm.ShowDialog();
					}
					else
					{
						// Mở Form Nhân viên (User)
						FrmNhanVien mainForm = new FrmNhanVien();
						mainForm.ShowDialog();
					}
					this.Close(); // Đóng hẳn form đăng nhập sau khi form chính đóng
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Đã xảy ra lỗi khi kết nối CSDL: {ex.Message}\nVui lòng kiểm tra kết nối CSDL và Entity User.", "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Stop);
			}
		}

		void ThoatUngDung(object s, EventArgs e)
		{
			DialogResult result = MessageBox.Show(
				"Bạn có chắc chắn muốn thoát ứng dụng?",
				"Xác nhận",
				MessageBoxButtons.YesNo,
				MessageBoxIcon.Question
			);

			if (result == DialogResult.Yes)
			{
				Application.Exit();
			}
		}
	}
}