using QLSach.DAL;
using QLSach.DAL.Models;
using System;
using System.Collections.Generic;

namespace QLSach.BUS
{
    public class NhanVienService   // ✅ thêm "public" vào đây
    {
        private readonly NhanVienDAL _dal = new NhanVienDAL();

        public List<NhanVien> GetAll() => _dal.GetAll();

        public void AddOrUpdate(int? maNV, string hoTen, string chucVu, string sdt)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                throw new Exception("Họ tên không được để trống!");

            if (string.IsNullOrWhiteSpace(chucVu))
                chucVu = "Nhân viên";

            var nv = new NhanVien
            {
                HoTen = hoTen.Trim(),
                ChucVu = chucVu.Trim(),
                SDT = string.IsNullOrWhiteSpace(sdt) ? null : sdt.Trim(),
            };

            if (maNV.HasValue)
            {
                nv.MaNV = maNV.Value;
                _dal.Update(nv);
            }
            else _dal.Add(nv);
        }

        public void Delete(int maNV)
        {
            if (!_dal.Delete(maNV))
                throw new Exception("Không thể xóa nhân viên (không tồn tại hoặc đang được tham chiếu).");
        }
    }
}
