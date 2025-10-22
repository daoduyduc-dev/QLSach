using QLSach.BUS;
using QLSach.DAL.Models;
using System;
using System.Windows.Forms;

namespace QLSach.UI
{
    public partial class frmDangNhap : Form
    {
        private readonly UserService _userService = new UserService();

        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtTenDangNhap.Text.Trim();
                string password = txtMatKhau.Text.Trim();

                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ✅ gọi Login và nhận về đối tượng UserAccount
                UserAccount user = _userService.Login(username, password);

                if (user != null)
                {
                    MessageBox.Show("✅ Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
