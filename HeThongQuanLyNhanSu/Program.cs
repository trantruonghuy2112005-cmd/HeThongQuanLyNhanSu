using System.Linq;
using HeThongQuanLyNhanSu.Context;
using HeThongQuanLyNhanSu.Forms;
using HeThongQuanLyNhanSu.Models;
namespace HeThongQuanLyNhanSu
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
			using (var db = new HrContext())
			{
				if (!db.Users.Any())
				{
					db.Users.Add(new User
					{
						TenDangNhap = "admin",
						MatKhau = "123"
					});
					db.SaveChanges();
				}
			}
			Application.Run(new FrmDangNhap());
		}
    }
}