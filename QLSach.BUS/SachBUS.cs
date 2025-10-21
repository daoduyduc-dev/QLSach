using QLSach.DAL;
using QLSach.DAL.Models;
using System;
using System.Collections.Generic;

namespace QLSach.BUS
{
    public class SachService
    {
        private readonly SachDAL _dal = new SachDAL();

        public List<Sach> GetAll() => _dal.GetAll();
        public List<Sach> Search(string keyword) => _dal.Search(keyword);

        public void AddOrUpdate(string maSach, string tenSach, int? namXB, int? maLoai, string hinhAnh)
        {
            // 1) Kiểm tra nhập liệu
            if (string.IsNullOrWhiteSpace(maSach) || string.IsNullOrWhiteSpace(tenSach) || !maLoai.HasValue)
                throw new Exception("Vui lòng nhập đầy đủ thông tin sách!");

            // 2) Kiểm tra mã sách 6 ký tự
            maSach = maSach.Trim();
            if (maSach.Length != 6) throw new Exception("Mã sách phải có 6 ký tự!");

            // 3) Kiểm tra năm XB (tùy chọn)
            if (namXB.HasValue && (namXB < 0 || namXB > DateTime.Now.Year + 1))
                throw new Exception("Năm xuất bản không hợp lệ.");

            var found = _dal.Find(maSach);
            var model = new Sach
            {
                MaSach = maSach,
                TenSach = tenSach.Trim(),
                NamXB = namXB,
                MaLoai = maLoai,
                HinhAnh = string.IsNullOrWhiteSpace(hinhAnh) ? null : hinhAnh.Trim()
            };

            if (found == null) _dal.Add(model);
            else _dal.Update(model);
        }

        public void Delete(string maSach)
        {
            if (string.IsNullOrWhiteSpace(maSach))
                throw new Exception("Vui lòng chọn Mã sách cần xóa.");
            if (!_dal.Delete(maSach.Trim()))
                throw new Exception("Sách cần xóa không tồn tại!");
        }
    }
}
