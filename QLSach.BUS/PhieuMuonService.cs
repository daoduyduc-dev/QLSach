using QLSach.DAL;
using QLSach.DAL.Models;
using System;
using System.Collections.Generic;

namespace QLSach.BUS
{
    public class PhieuMuonService
    {
        private readonly PhieuMuonDAL _phieuDAL = new PhieuMuonDAL();
        private readonly ChiTietPhieuMuonDAL _ctDAL = new ChiTietPhieuMuonDAL();

        public List<PhieuMuon> GetAll() => _phieuDAL.GetAll();

        public void TaoPhieu(int maDG, int maNV, List<string> maSachList)
        {
            if (maDG <= 0 || maNV <= 0)
                throw new Exception("Vui lòng chọn độc giả và nhân viên!");

            if (maSachList == null || maSachList.Count == 0)
                throw new Exception("Chưa chọn sách để mượn!");

            var pm = new PhieuMuon
            {
                MaDG = maDG,
                MaNV = maNV,
                NgayMuon = DateTime.Now,
                TrangThai = "Đang mượn"
            };

            _phieuDAL.Add(pm);

            foreach (var ma in maSachList)
                _ctDAL.Add(new ChiTietPhieuMuon { MaPhieu = pm.MaPhieu, MaSach = ma });
        }

        public void TraSach(int maPhieu)
        {
            var phieu = _phieuDAL.Find(maPhieu);
            if (phieu == null) throw new Exception("Không tìm thấy phiếu mượn.");

            phieu.TrangThai = "Đã trả";
            phieu.NgayTra = DateTime.Now;

            _phieuDAL.Update(phieu);
        }

        public void XoaPhieu(int maPhieu) => _phieuDAL.Delete(maPhieu);
    }
}
