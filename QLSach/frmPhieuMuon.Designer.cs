using System;
using System.Drawing;
using System.Windows.Forms;

namespace QLSach.UI
{
    partial class frmPhieuMuon
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private GroupBox grpNhap;
        private ComboBox cboDocGia;
        private ComboBox cboNhanVien;
        private CheckedListBox lstSach;
        private Button btnTaoPhieu;
        private Button btnTraSach;
        private Button btnXoa;
        private Button btnExportExcel;
        private Label lblDocGia;
        private Label lblNhanVien;
        private Label lblSach;
        private DataGridView dgvPhieu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpNhap = new System.Windows.Forms.GroupBox();
            this.lblDocGia = new System.Windows.Forms.Label();
            this.cboDocGia = new System.Windows.Forms.ComboBox();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblSach = new System.Windows.Forms.Label();
            this.lstSach = new System.Windows.Forms.CheckedListBox();
            this.btnTaoPhieu = new System.Windows.Forms.Button();
            this.btnTraSach = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.dgvPhieu = new System.Windows.Forms.DataGridView();
            this.grpNhap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(950, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "📘 DANH SÁCH PHIẾU MƯỢN";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpNhap
            // 
            this.grpNhap.BackColor = System.Drawing.Color.AliceBlue;
            this.grpNhap.Controls.Add(this.lblDocGia);
            this.grpNhap.Controls.Add(this.cboDocGia);
            this.grpNhap.Controls.Add(this.lblNhanVien);
            this.grpNhap.Controls.Add(this.cboNhanVien);
            this.grpNhap.Controls.Add(this.lblSach);
            this.grpNhap.Controls.Add(this.lstSach);
            this.grpNhap.Controls.Add(this.btnTaoPhieu);
            this.grpNhap.Controls.Add(this.btnTraSach);
            this.grpNhap.Controls.Add(this.btnXoa);
            this.grpNhap.Controls.Add(this.btnExportExcel);
            this.grpNhap.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpNhap.ForeColor = System.Drawing.Color.Navy;
            this.grpNhap.Location = new System.Drawing.Point(20, 70);
            this.grpNhap.Name = "grpNhap";
            this.grpNhap.Size = new System.Drawing.Size(360, 391);
            this.grpNhap.TabIndex = 1;
            this.grpNhap.TabStop = false;
            this.grpNhap.Text = "📝 Tạo phiếu mượn";
            this.grpNhap.Enter += new System.EventHandler(this.grpNhap_Enter);
            // 
            // lblDocGia
            // 
            this.lblDocGia.Location = new System.Drawing.Point(6, 40);
            this.lblDocGia.Name = "lblDocGia";
            this.lblDocGia.Size = new System.Drawing.Size(98, 23);
            this.lblDocGia.TabIndex = 0;
            this.lblDocGia.Text = "Độc giả:";
            // 
            // cboDocGia
            // 
            this.cboDocGia.Location = new System.Drawing.Point(110, 37);
            this.cboDocGia.Name = "cboDocGia";
            this.cboDocGia.Size = new System.Drawing.Size(220, 31);
            this.cboDocGia.TabIndex = 1;
            // 
            // lblNhanVien
            // 
            this.lblNhanVien.Location = new System.Drawing.Point(6, 80);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Size = new System.Drawing.Size(98, 23);
            this.lblNhanVien.TabIndex = 2;
            this.lblNhanVien.Text = "Nhân viên:";
            // 
            // cboNhanVien
            // 
            this.cboNhanVien.Location = new System.Drawing.Point(110, 77);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(220, 31);
            this.cboNhanVien.TabIndex = 3;
            // 
            // lblSach
            // 
            this.lblSach.Location = new System.Drawing.Point(6, 120);
            this.lblSach.Name = "lblSach";
            this.lblSach.Size = new System.Drawing.Size(98, 23);
            this.lblSach.TabIndex = 4;
            this.lblSach.Text = "Chọn sách:";
            // 
            // lstSach
            // 
            this.lstSach.Location = new System.Drawing.Point(8, 157);
            this.lstSach.Name = "lstSach";
            this.lstSach.Size = new System.Drawing.Size(320, 129);
            this.lstSach.TabIndex = 5;
            // 
            // btnTaoPhieu
            // 
            this.btnTaoPhieu.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnTaoPhieu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTaoPhieu.ForeColor = System.Drawing.Color.White;
            this.btnTaoPhieu.Location = new System.Drawing.Point(12, 305);
            this.btnTaoPhieu.Name = "btnTaoPhieu";
            this.btnTaoPhieu.Size = new System.Drawing.Size(92, 34);
            this.btnTaoPhieu.TabIndex = 6;
            this.btnTaoPhieu.Text = "➕ Tạo phiếu";
            this.btnTaoPhieu.UseVisualStyleBackColor = false;
            this.btnTaoPhieu.Click += new System.EventHandler(this.btnTaoPhieu_Click);
            // 
            // btnTraSach
            // 
            this.btnTraSach.BackColor = System.Drawing.Color.Goldenrod;
            this.btnTraSach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTraSach.ForeColor = System.Drawing.Color.White;
            this.btnTraSach.Location = new System.Drawing.Point(122, 305);
            this.btnTraSach.Name = "btnTraSach";
            this.btnTraSach.Size = new System.Drawing.Size(92, 34);
            this.btnTraSach.TabIndex = 7;
            this.btnTraSach.Text = "📦 Trả sách";
            this.btnTraSach.UseVisualStyleBackColor = false;
            this.btnTraSach.Click += new System.EventHandler(this.btnTraSach_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.Color.IndianRed;
            this.btnXoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoa.ForeColor = System.Drawing.Color.White;
            this.btnXoa.Location = new System.Drawing.Point(232, 305);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(92, 34);
            this.btnXoa.TabIndex = 8;
            this.btnXoa.Text = "🗑️ Xóa";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.SteelBlue;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(92, 352);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(152, 33);
            this.btnExportExcel.TabIndex = 9;
            this.btnExportExcel.Text = "📊 Xuất Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // dgvPhieu
            // 
            this.dgvPhieu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPhieu.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.SteelBlue;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPhieu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvPhieu.ColumnHeadersHeight = 29;
            this.dgvPhieu.EnableHeadersVisualStyles = false;
            this.dgvPhieu.Location = new System.Drawing.Point(400, 70);
            this.dgvPhieu.Name = "dgvPhieu";
            this.dgvPhieu.ReadOnly = true;
            this.dgvPhieu.RowHeadersWidth = 51;
            this.dgvPhieu.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPhieu.Size = new System.Drawing.Size(530, 380);
            this.dgvPhieu.TabIndex = 2;
            // 
            // frmPhieuMuon
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(950, 500);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.grpNhap);
            this.Controls.Add(this.dgvPhieu);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Name = "frmPhieuMuon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "📚 Quản lý Mượn & Trả Sách";
            this.Load += new System.EventHandler(this.frmPhieuMuon_Load);
            this.grpNhap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhieu)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
