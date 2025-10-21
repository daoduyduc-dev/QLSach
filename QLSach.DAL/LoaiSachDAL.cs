using QLSach.DAL.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace QLSach.DAL
{
    public class LoaiSachDAL
    {
        public List<LoaiSach> GetAll()
        {
            using (var db = new ModelsQLSachDB())
                return db.LoaiSach.OrderBy(x => x.TenLoai).ToList();
        }

        public LoaiSach Find(int maLoai)
        {
            using (var db = new ModelsQLSachDB())
                return db.LoaiSach.Find(maLoai);
        }

        public void Add(LoaiSach loai)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.LoaiSach.Add(loai);
                db.SaveChanges();
            }
        }

        public void Update(LoaiSach loai)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.Entry(loai).State = EntityState.Modified;
                db.SaveChanges();
            }
        }

        public bool Delete(int maLoai)
        {
            using (var db = new ModelsQLSachDB())
            {
                var loai = db.LoaiSach.Include(l => l.Sach).FirstOrDefault(l => l.MaLoai == maLoai);
                if (loai == null) return false;
                if (loai.Sach != null && loai.Sach.Any()) return false; // đang có sách tham chiếu
                db.LoaiSach.Remove(loai);
                db.SaveChanges();
                return true;
            }
        }
    }
}
