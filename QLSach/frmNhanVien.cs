using QLSach.BUS;
using QLSach.DAL.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QLSach.UI
{
    public partial class frmNhanVien : Form
    {
        private readonly NhanVienService _service = new NhanVienService();

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvNhanVien.DataSource = _service.GetAll()
                .Select(n => new
                {
                    n.MaNV,
                    n.HoTen,
                    n.ChucVu,
                    n.SDT,
                }).ToList();
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvNhanVien.Rows[e.RowIndex];
            txtMaNV.Text = row.Cells["MaNV"].Value?.ToString();
            txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            txtChucVu.Text = row.Cells["ChucVu"].Value?.ToString();
            txtSDT.Text = row.Cells["SDT"].Value?.ToString();

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                _service.AddOrUpdate(null, txtHoTen.Text, txtChucVu.Text, txtSDT.Text);
                MessageBox.Show("✅ Thêm nhân viên thành công!");
                LoadData(); ResetForm();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaNV.Text)) return;
                _service.AddOrUpdate(int.Parse(txtMaNV.Text), txtHoTen.Text, txtChucVu.Text, txtSDT.Text);
                MessageBox.Show("✏️ Cập nhật thành công!");
                LoadData(); ResetForm();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNV.Text)) return;
            var confirm = MessageBox.Show("Xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _service.Delete(int.Parse(txtMaNV.Text));
                    MessageBox.Show("🗑️ Xóa thành công!");
                    LoadData(); ResetForm();
                }
                catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e) => ResetForm();

        private void ResetForm()
        {
            txtMaNV.Clear(); txtHoTen.Clear(); txtChucVu.Clear();
            txtSDT.Clear();
        }
    }
}
