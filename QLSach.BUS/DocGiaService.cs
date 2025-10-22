using QLSach.DAL;
using QLSach.DAL.Models;
using System;
using System.Collections.Generic;

namespace QLSach.BUS
{
    public class DocGiaService
    {
        private readonly DocGiaDAL _dal = new DocGiaDAL();

        public List<DocGia> GetAll() => _dal.GetAll();

        public void AddOrUpdate(int? ma, string hoTen, DateTime? ngaySinh, string diaChi, string sdt)
        {
            if (string.IsNullOrWhiteSpace(hoTen))
                throw new Exception("Họ tên không được để trống.");

            var model = new DocGia
            {
                MaDG = ma ?? 0,
                HoTen = hoTen.Trim(),
                NgaySinh = ngaySinh,
                DiaChi = diaChi?.Trim(),
                SDT = sdt?.Trim()
            };

            if (ma == null || ma == 0)
                _dal.Add(model);
            else
                _dal.Update(model);
        }

        public void Delete(int id)
        {
            if (!_dal.Delete(id))
                throw new Exception("Không thể xóa độc giả (đang có phiếu mượn).");
        }
    }
}
