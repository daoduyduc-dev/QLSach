using QLSach.DAL.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace QLSach.DAL
{
    public class DocGiaDAL
    {
        public List<DocGia> GetAll()
        {
            using (var db = new ModelsQLSachDB())
                return db.DocGia.OrderBy(x => x.HoTen).ToList();
        }

        public DocGia Find(int id)
        {
            using (var db = new ModelsQLSachDB())
                return db.DocGia.Find(id);
        }

        public void Add(DocGia dg)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.DocGia.Add(dg);
                db.SaveChanges();
            }
        }

        public void Update(DocGia dg)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.Entry(dg).State = EntityState.Modified;
                db.SaveChanges();
            }
        }

        public bool Delete(int id)
        {
            using (var db = new ModelsQLSachDB())
            {
                var dg = db.DocGia.Find(id);
                if (dg == null) return false;

                // Không xóa nếu có phiếu mượn liên kết
                bool hasLoan = db.PhieuMuon.Any(p => p.MaDG == id);
                if (hasLoan) return false;

                db.DocGia.Remove(dg);
                db.SaveChanges();
                return true;
            }
        }
    }
}
