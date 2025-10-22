using QLSach.BUS;
using System;
using System.Windows.Forms;

namespace QLSach.UI
{
    public partial class frmLoaiSach : Form
    {
        private readonly LoaiSachService _service = new LoaiSachService();

        public frmLoaiSach() => InitializeComponent();

        private void frmLoaiSach_Load(object sender, EventArgs e) => LoadData();

        private void LoadData()
        {
            dgvLoaiSach.DataSource = _service.GetAll();
            if (dgvLoaiSach.Columns.Contains("Sach"))
                dgvLoaiSach.Columns["Sach"].Visible = false;
        }

        private void dgvLoaiSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            txtMaLoai.Text = dgvLoaiSach.Rows[e.RowIndex].Cells["MaLoai"].Value?.ToString();
            txtTenLoai.Text = dgvLoaiSach.Rows[e.RowIndex].Cells["TenLoai"].Value?.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                _service.Add(txtTenLoai.Text);
                MessageBox.Show("Thêm thể loại thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                txtTenLoai.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void btnSua_Click(object sender, EventArgs e)
        {
            _service.Update(int.Parse(txtMaLoai.Text), txtTenLoai.Text);
            MessageBox.Show("Cập nhật thành công!"); LoadData();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Xóa loại này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _service.Delete(int.Parse(txtMaLoai.Text));
                LoadData(); txtMaLoai.Clear(); txtTenLoai.Clear();
            }
        }
    }
}
