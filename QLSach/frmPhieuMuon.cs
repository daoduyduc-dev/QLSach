using ClosedXML.Excel;
using QLSach.BUS;
using QLSach.DAL.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QLSach.UI
{
    public partial class frmPhieuMuon : Form
    {
        private readonly PhieuMuonService _phieuService = new PhieuMuonService();
        private readonly DocGiaService _docGiaService = new DocGiaService();
        private readonly NhanVienService _nhanVienService = new NhanVienService();
        private readonly SachService _sachService = new SachService();

        public frmPhieuMuon()
        {
            InitializeComponent();
        }

        private void frmPhieuMuon_Load(object sender, EventArgs e)
        {
            LoadCombos();
            LoadSachList();
            LoadPhieu();
        }

        private void LoadCombos()
        {
            cboDocGia.DataSource = _docGiaService.GetAll();
            cboDocGia.DisplayMember = "HoTen";
            cboDocGia.ValueMember = "MaDG";

            cboNhanVien.DataSource = _nhanVienService.GetAll();
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNV";
        }

        private void LoadSachList()
        {
            lstSach.Items.Clear();
            var ds = _sachService.GetAll();
            foreach (var s in ds)
                lstSach.Items.Add($"{s.MaSach} - {s.TenSach}");
        }

        private void LoadPhieu()
        {
            dgvPhieu.DataSource = _phieuService.GetAll()
                .Select(p => new
                {
                    p.MaPhieu,
                    DocGia = p.DocGia?.HoTen,
                    NhanVien = p.NhanVien?.HoTen,
                    p.NgayMuon,
                    p.NgayTra,
                    p.TrangThai
                }).ToList();
        }

        private void btnTaoPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstSach.CheckedItems.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn ít nhất một sách để mượn!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int maDG = (int)cboDocGia.SelectedValue;
                int maNV = (int)cboNhanVien.SelectedValue;

                List<string> maSachList = lstSach.CheckedItems
                    .Cast<string>()
                    .Select(i => i.Split('-')[0].Trim())
                    .ToList();

                _phieuService.TaoPhieu(maDG, maNV, maSachList);

                MessageBox.Show("✅ Tạo phiếu mượn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPhieu();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTraSach_Click(object sender, EventArgs e)
        {
            if (dgvPhieu.CurrentRow == null)
            {
                MessageBox.Show("Chọn phiếu muốn trả!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maPhieu = Convert.ToInt32(dgvPhieu.CurrentRow.Cells["MaPhieu"].Value);
            try
            {
                _phieuService.TraSach(maPhieu);
                MessageBox.Show("✅ Đã cập nhật trả sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPhieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi khi trả sách: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvPhieu.CurrentRow == null) return;
            int maPhieu = Convert.ToInt32(dgvPhieu.CurrentRow.Cells["MaPhieu"].Value);
            var confirm = MessageBox.Show("Xóa phiếu này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _phieuService.XoaPhieu(maPhieu);
                    LoadPhieu();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("❌ " + ex.Message);
                }
            }
        }

        // ✅ Nút xuất Excel
        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog { Filter = "Excel Files|*.xlsx", Title = "Xuất danh sách phiếu mượn" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        var ds = _phieuService.GetAll();

                        using (var workbook = new XLWorkbook())
                        {
                            var ws = workbook.Worksheets.Add("PhieuMuon");

                            ws.Cell(1, 1).Value = "Mã Phiếu";
                            ws.Cell(1, 2).Value = "Độc Giả";
                            ws.Cell(1, 3).Value = "Nhân Viên";
                            ws.Cell(1, 4).Value = "Ngày Mượn";
                            ws.Cell(1, 5).Value = "Ngày Trả";
                            ws.Cell(1, 6).Value = "Trạng Thái";

                            var header = ws.Range(1, 1, 1, 6);
                            header.Style.Font.Bold = true;
                            header.Style.Fill.BackgroundColor = XLColor.LightGray;

                            int row = 2;
                            foreach (var p in ds)
                            {
                                ws.Cell(row, 1).Value = p.MaPhieu;
                                ws.Cell(row, 2).Value = p.DocGia?.HoTen;
                                ws.Cell(row, 3).Value = p.NhanVien?.HoTen;
                                ws.Cell(row, 4).Value = p.NgayMuon.ToString("dd/MM/yyyy");
                                ws.Cell(row, 5).Value = p.NgayTra?.ToString("dd/MM/yyyy") ?? "";
                                ws.Cell(row, 6).Value = p.TrangThai;
                                row++;
                            }

                            ws.Columns().AdjustToContents();
                            workbook.SaveAs(sfd.FileName);
                        }

                        MessageBox.Show("📊 Xuất Excel thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("❌ Lỗi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            for (int i = 0; i < lstSach.Items.Count; i++)
                lstSach.SetItemChecked(i, false);

            if (cboDocGia.Items.Count > 0)
                cboDocGia.SelectedIndex = 0;
            if (cboNhanVien.Items.Count > 0)
                cboNhanVien.SelectedIndex = 0;
        }

        private void grpNhap_Enter(object sender, EventArgs e)
        {

        }
    }
}
