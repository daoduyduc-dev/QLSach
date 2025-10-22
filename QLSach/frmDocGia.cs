using QLSach.BUS;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QLSach.UI
{
    public partial class frmDocGia : Form
    {
        private readonly DocGiaService _service = new DocGiaService();

        public frmDocGia()
        {
            InitializeComponent();
        }

        private void frmDocGia_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvDocGia.DataSource = _service.GetAll()
                .Select(d => new
                {
                    d.MaDG,
                    d.HoTen,
                    d.NgaySinh,
                    d.DiaChi,
                    d.SDT
                }).ToList();
        }

        private void dgvDocGia_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvDocGia.Rows[e.RowIndex];
            txtMaDG.Text = row.Cells["MaDG"].Value?.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            txtSDT.Text = row.Cells["SDT"].Value?.ToString();

            if (row.Cells["NgaySinh"].Value != null)
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
            else
                dtpNgaySinh.Value = DateTime.Now;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                _service.AddOrUpdate(null, txtHoTen.Text, dtpNgaySinh.Value, txtDiaChi.Text, txtSDT.Text);
                MessageBox.Show("✅ Thêm độc giả thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaDG.Text)) return;
                _service.AddOrUpdate(int.Parse(txtMaDG.Text), txtHoTen.Text, dtpNgaySinh.Value, txtDiaChi.Text, txtSDT.Text);
                MessageBox.Show("✏️ Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDG.Text)) return;

            var confirm = MessageBox.Show("Bạn có chắc chắn muốn xóa độc giả này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _service.Delete(int.Parse(txtMaDG.Text));
                    MessageBox.Show("🗑️ Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtMaDG.Clear();
            txtHoTen.Clear();
            txtDiaChi.Clear();
            txtSDT.Clear();
            dtpNgaySinh.Value = DateTime.Now;
        }
    }
}
