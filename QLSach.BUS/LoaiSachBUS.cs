using QLSach.DAL;
using QLSach.DAL.Models;
using System.Collections.Generic;

namespace QLSach.BUS
{
    public class LoaiSachService
    {
        private readonly LoaiSachDAL _dal = new LoaiSachDAL();

        public List<LoaiSach> GetAll() => _dal.GetAll();

        public void Add(string tenLoai)
        {
            if (string.IsNullOrWhiteSpace(tenLoai))
                throw new System.Exception("Tên loại không được để trống.");
            _dal.Add(new LoaiSach { TenLoai = tenLoai.Trim() });
        }

        public void Update(int maLoai, string tenLoai)
        {
            if (maLoai <= 0) throw new System.Exception("Mã loại không hợp lệ.");
            if (string.IsNullOrWhiteSpace(tenLoai)) throw new System.Exception("Tên loại không được để trống.");
            _dal.Update(new LoaiSach { MaLoai = maLoai, TenLoai = tenLoai.Trim() });
        }

        public void Delete(int maLoai)
        {
            if (!_dal.Delete(maLoai))
                throw new System.Exception("Không thể xóa loại sách (không tồn tại hoặc đang có sách tham chiếu).");
        }
    }
}
