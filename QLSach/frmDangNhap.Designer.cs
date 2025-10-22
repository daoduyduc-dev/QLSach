using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace QLSach.UI
{
    partial class frmDangNhap
    {
        private IContainer components = null;
        private Label lblTitle;
        private Label lblHeader;
        private Label lblTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private Button btnDangNhap;
        private Button btnThoat;
        private Panel pnlContainer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblHeader = new Label();
            this.lblTenDangNhap = new Label();
            this.lblMatKhau = new Label();
            this.txtTenDangNhap = new TextBox();
            this.txtMatKhau = new TextBox();
            this.btnDangNhap = new Button();
            this.btnThoat = new Button();
            this.pnlContainer = new Panel();

            this.pnlContainer.SuspendLayout();
            this.SuspendLayout();

            // ===== FORM =====
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(420, 360);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "🔐 Đăng nhập hệ thống";

            // ===== TIÊU ĐỀ TRÊN CÙNG =====
            this.lblTitle.Dock = DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Text = "📘 HỆ THỐNG QUẢN LÝ SÁCH";
            this.lblTitle.Height = 60;

            // ===== PANEL CHÍNH =====
            this.pnlContainer.BackColor = System.Drawing.Color.AliceBlue;
            this.pnlContainer.BorderStyle = BorderStyle.FixedSingle;
            this.pnlContainer.Location = new System.Drawing.Point(35, 90);
            this.pnlContainer.Size = new System.Drawing.Size(350, 240);

            // ===== NHÃN “ĐĂNG NHẬP” (THAY CHO ẢNH) =====
            this.lblHeader.Text = "ĐĂNG NHẬP";
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHeader.Location = new System.Drawing.Point(0, 15);
            this.lblHeader.Size = new System.Drawing.Size(350, 35);

            // ===== TÊN ĐĂNG NHẬP =====
            this.lblTenDangNhap.Text = "Tên đăng nhập:";
            this.lblTenDangNhap.Location = new System.Drawing.Point(35, 70);
            this.lblTenDangNhap.Size = new System.Drawing.Size(130, 25);

            this.txtTenDangNhap.Location = new System.Drawing.Point(170, 67);
            this.txtTenDangNhap.Size = new System.Drawing.Size(150, 25);

            // ===== MẬT KHẨU =====
            this.lblMatKhau.Text = "Mật khẩu:";
            this.lblMatKhau.Location = new System.Drawing.Point(35, 110);
            this.lblMatKhau.Size = new System.Drawing.Size(130, 25);

            this.txtMatKhau.Location = new System.Drawing.Point(170, 107);
            this.txtMatKhau.Size = new System.Drawing.Size(150, 25);
            this.txtMatKhau.PasswordChar = '●';

            // ===== NÚT ĐĂNG NHẬP =====
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.FlatStyle = FlatStyle.Flat;
            this.btnDangNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDangNhap.Location = new System.Drawing.Point(60, 165);
            this.btnDangNhap.Size = new System.Drawing.Size(110, 35);
            this.btnDangNhap.Click += new EventHandler(this.btnDangNhap_Click);

            // ===== NÚT THOÁT =====
            this.btnThoat.Text = "Thoát";
            this.btnThoat.BackColor = System.Drawing.Color.IndianRed;
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.FlatStyle = FlatStyle.Flat;
            this.btnThoat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThoat.Location = new System.Drawing.Point(180, 165);
            this.btnThoat.Size = new System.Drawing.Size(110, 35);
            this.btnThoat.Click += new EventHandler(this.btnThoat_Click);

            // ===== THÊM CONTROL VÀO PANEL =====
            this.pnlContainer.Controls.Add(this.lblHeader);
            this.pnlContainer.Controls.Add(this.lblTenDangNhap);
            this.pnlContainer.Controls.Add(this.txtTenDangNhap);
            this.pnlContainer.Controls.Add(this.lblMatKhau);
            this.pnlContainer.Controls.Add(this.txtMatKhau);
            this.pnlContainer.Controls.Add(this.btnDangNhap);
            this.pnlContainer.Controls.Add(this.btnThoat);

            // ===== THÊM VÀO FORM =====
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlContainer);

            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
