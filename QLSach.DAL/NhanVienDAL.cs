using QLSach.DAL.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace QLSach.DAL
{
    public class NhanVienDAL
    {
        public List<NhanVien> GetAll()
        {
            using (var db = new ModelsQLSachDB())
                return db.NhanVien.OrderBy(x => x.HoTen).ToList();
        }

        public NhanVien Find(int id)
        {
            using (var db = new ModelsQLSachDB())
                return db.NhanVien.Find(id);
        }

        public void Add(NhanVien nv)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.NhanVien.Add(nv);
                db.SaveChanges();
            }
        }

        public void Update(NhanVien nv)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.Entry(nv).State = EntityState.Modified;
                db.SaveChanges();
            }
        }

        public bool Delete(int id)
        {
            using (var db = new ModelsQLSachDB())
            {
                var nv = db.NhanVien.Find(id);
                if (nv == null) return false;

                // Không xóa nếu nhân viên đang có phiếu mượn
                bool hasLoan = db.PhieuMuon.Any(p => p.MaNV == id);
                if (hasLoan) return false;

                db.NhanVien.Remove(nv);
                db.SaveChanges();
                return true;
            }
        }
    }
}
