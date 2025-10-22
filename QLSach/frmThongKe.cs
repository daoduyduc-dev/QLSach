using QLSach.DAL.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace QLSach.UI
{
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            using (var db = new ModelsQLSachDB())
            {
                var data = db.Sach
                    .GroupBy(s => s.LoaiSach.TenLoai)
                    .Select(g => new { TenLoai = g.Key, SoLuong = g.Count() })
                    .OrderByDescending(g => g.SoLuong)
                    .ToList();

                dgvThongKe.DataSource = data;
                DinhDangBang();
            }
        }

        private void DinhDangBang()
        {
            dgvThongKe.EnableHeadersVisualStyles = false;
            dgvThongKe.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            dgvThongKe.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvThongKe.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvThongKe.RowsDefaultCellStyle.BackColor = Color.White;
            dgvThongKe.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            dgvThongKe.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvThongKe.GridColor = Color.LightGray;
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
