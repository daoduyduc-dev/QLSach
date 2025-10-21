using QLSach.DAL.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QLSach.UI
{
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, System.EventArgs e)
        {
            using (var db = new ModelsQLSachDB())
            {
                var data = db.Sach
                    .GroupBy(s => s.LoaiSach.TenLoai)
                    .Select(g => new { TenLoai = g.Key, SoLuong = g.Count() })
                    .ToList();
                dgvThongKe.DataSource = data;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
