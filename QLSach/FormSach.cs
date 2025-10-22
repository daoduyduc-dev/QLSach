using ClosedXML.Excel;
using OfficeOpenXml;
using QLSach.BUS;
using QLSach.DAL.Models;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;


namespace QLSach.UI
{
    public partial class frmSach : Form
    {
        private readonly SachService _sachService = new SachService();
        private readonly LoaiSachService _loaiService = new LoaiSachService();
        private string _fileAnhDaChon = null;

        public frmSach()
        {
            InitializeComponent();
        }

        private void frmSach_Load(object sender, EventArgs e)
        {
            LoadLoai();
            LoadSach();
            LoadLoaiFilter();
            CustomizeUI();
        }

        private void CustomizeUI()
        {
            dgvSach.EnableHeadersVisualStyles = false;
            dgvSach.ColumnHeadersDefaultCellStyle.BackColor = Color.LightSteelBlue;
            dgvSach.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.BackColor = Color.WhiteSmoke;
            grpNhap.BackColor = Color.AliceBlue;
        }

        private void LoadLoai()
        {
            var ds = _loaiService.GetAll();
            cboLoaiSach.DataSource = ds;
            cboLoaiSach.DisplayMember = "TenLoai";
            cboLoaiSach.ValueMember = "MaLoai";
        }

        private void LoadLoaiFilter()
        {
            var ds = _loaiService.GetAll();
            ds.Insert(0, new LoaiSach { MaLoai = 0, TenLoai = "Tất cả" });
            cboLocLoai.DataSource = ds;
            cboLocLoai.DisplayMember = "TenLoai";
            cboLocLoai.ValueMember = "MaLoai";
        }

        private void LoadSach()
        {
            var ds = _sachService.GetAll()
                .Select(s => new
                {
                    s.MaSach,
                    s.TenSach,
                    s.NamXB,
                    s.MaLoai, // ✅ thêm cột này để chọn loại trong cbo
                    TenLoai = s.LoaiSach != null ? s.LoaiSach.TenLoai : "",
                    s.HinhAnh
                })
                .ToList();

            dgvSach.DataSource = ds;

            if (dgvSach.Columns.Contains("MaLoai"))
                dgvSach.Columns["MaLoai"].Visible = false;
            if (dgvSach.Columns.Contains("HinhAnh"))
                dgvSach.Columns["HinhAnh"].Visible = false;
        }

        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvSach.Rows[e.RowIndex];

            txtMaSach.Text = row.Cells["MaSach"].Value?.ToString();
            txtTenSach.Text = row.Cells["TenSach"].Value?.ToString();
            txtNamXB.Text = row.Cells["NamXB"].Value?.ToString();

            if (row.Cells["MaLoai"].Value != null)
                cboLoaiSach.SelectedValue = Convert.ToInt32(row.Cells["MaLoai"].Value);
            else
                cboLoaiSach.SelectedIndex = -1;

            _fileAnhDaChon = row.Cells["HinhAnh"].Value?.ToString();
            HienThiAnh(_fileAnhDaChon);
        }


        private void HienThiAnh(string fileName)
        {
            picAnh.Image = null;
            if (string.IsNullOrWhiteSpace(fileName)) return;
            var full = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", fileName);
            if (File.Exists(full))
            {
                using (var fs = new FileStream(full, FileMode.Open, FileAccess.Read))
                {
                    picAnh.Image = Image.FromStream(fs);
                }
            }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    var folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                    var newFile = $"{DateTime.Now:yyyyMMddHHmmssfff}{Path.GetExtension(ofd.FileName)}";
                    File.Copy(ofd.FileName, Path.Combine(folder, newFile), true);
                    _fileAnhDaChon = newFile;
                    HienThiAnh(_fileAnhDaChon);
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                int? nam = null;
                if (int.TryParse(txtNamXB.Text, out int n))
                    nam = n;

                _sachService.AddOrUpdate(txtMaSach.Text, txtTenSach.Text, nam,
                    cboLoaiSach.SelectedValue as int?, _fileAnhDaChon);
                MessageBox.Show("Thêm mới / cập nhật thành công!");
                LoadSach(); ResetForm();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text)) return;
            var confirm = MessageBox.Show("Bạn có muốn xóa không?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _sachService.Delete(txtMaSach.Text.Trim());
                MessageBox.Show("Xóa thành công!");
                LoadSach(); ResetForm();
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            var kw = txtSearch.Text;
            var ds = _sachService.Search(kw)
                .Select(s => new
                {
                    s.MaSach,
                    s.TenSach,
                    s.NamXB,
                    s.MaLoai,
                    TenLoai = s.LoaiSach != null ? s.LoaiSach.TenLoai : "",
                    s.HinhAnh
                }).ToList();
            dgvSach.DataSource = ds;
            dgvSach.Columns["MaLoai"].Visible = false;
            if (dgvSach.Columns.Contains("HinhAnh"))
                dgvSach.Columns["HinhAnh"].Visible = false;
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            int maLoai = (int)cboLocLoai.SelectedValue;
            var ds = _sachService.GetAll();

            if (maLoai != 0)
                ds = ds.Where(s => s.MaLoai == maLoai).ToList();

            dgvSach.DataSource = ds.Select(s => new
            {
                s.MaSach,
                s.TenSach,
                s.NamXB,
                s.MaLoai,
                TenLoai = s.LoaiSach != null ? s.LoaiSach.TenLoai : "",
                s.HinhAnh // ✅ thêm dòng này
            }).ToList();

            if (dgvSach.Columns.Contains("MaLoai"))
                dgvSach.Columns["MaLoai"].Visible = false;
            if (dgvSach.Columns.Contains("HinhAnh"))
                dgvSach.Columns["HinhAnh"].Visible = false;
        }



        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Files|*.xlsx" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        // Tạo workbook và worksheet
                        using (var workbook = new XLWorkbook())
                        {
                            var ws = workbook.Worksheets.Add("DanhSachSach");

                            // Header
                            ws.Cell(1, 1).Value = "MÃ SÁCH";
                            ws.Cell(1, 2).Value = "TÊN SÁCH";
                            ws.Cell(1, 3).Value = "NĂM XUẤT BẢN";
                            ws.Cell(1, 4).Value = "THỂ LOẠI";

                            // In đậm hàng tiêu đề
                            var headerRange = ws.Range(1, 1, 1, 4);
                            headerRange.Style.Font.Bold = true;
                            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                            // Ghi dữ liệu
                            var list = _sachService.GetAll();
                            int row = 2;
                            foreach (var s in list)
                            {
                                ws.Cell(row, 1).Value = s.MaSach;
                                ws.Cell(row, 2).Value = s.TenSach;
                                ws.Cell(row, 3).Value = s.NamXB.HasValue ? s.NamXB.Value.ToString() : "";
                                ws.Cell(row, 4).Value = s.LoaiSach?.TenLoai ?? "";
                                row++;
                            }

                            // Tự căn chỉnh độ rộng cột
                            ws.Columns().AdjustToContents();

                            // Lưu file
                            workbook.SaveAs(sfd.FileName);
                        }

                        MessageBox.Show("✅ Xuất Excel thành công!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi xuất Excel: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm(); LoadSach();
        }

        private void ResetForm()
        {
            txtMaSach.Clear(); txtTenSach.Clear(); txtNamXB.Clear();
            txtSearch.Clear(); _fileAnhDaChon = null; picAnh.Image = null;
            if (cboLoaiSach.Items.Count > 0) cboLoaiSach.SelectedIndex = 0;
        }

        private void mnuQuanLyLoaiSach_Click(object sender, EventArgs e)
        {
            using (var f = new frmLoaiSach())
            {
                f.FormClosed += (s, a) =>
                {
                    LoadLoai();
                    LoadLoaiFilter();
                };
                f.ShowDialog(this);
            }
        }


        private void mnuThongKe_Click(object sender, EventArgs e)
        {
            using (var f = new frmThongKe()) f.ShowDialog(this);
        }

        private void mnuThoat_Click(object sender, EventArgs e) => Close();

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            frmThongKe f = new frmThongKe();
            f.ShowDialog(); // mở dạng dialog (chặn form chính)
        }

        private void quảnLýĐộcGiảToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmDocGia().ShowDialog();
        }

        private void quảnLýNhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new frmNhanVien().ShowDialog();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new frmPhieuMuon().ShowDialog();
        }
    }
}
