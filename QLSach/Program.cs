using System;
using System.Windows.Forms;

namespace QLSach.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Bước 1: Mở form đăng nhập trước
            using (var frmLogin = new frmDangNhap())
            {
                if (frmLogin.ShowDialog() == DialogResult.OK)
                {
                    // Bước 2: Nếu đăng nhập thành công → mở form chính (frmSach)
                    Application.Run(new frmSach());
                }
                else
                {
                    // Thoát nếu người dùng hủy hoặc đăng nhập thất bại
                    Application.Exit();
                }
            }
        }
    }
}
