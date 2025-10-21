using QLSach.DAL.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace QLSach.DAL
{
    public class SachDAL
    {
        public List<Sach> GetAll()
        {
            using (var db = new ModelsQLSachDB())
                return db.Sach.Include(s => s.LoaiSach)
                              .OrderByDescending(s => s.NamXB)
                              .ToList();
        }

        public Sach Find(string ma)
        {
            using (var db = new ModelsQLSachDB())
                return db.Sach.FirstOrDefault(x => x.MaSach == ma);
        }

        public void Add(Sach s)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.Sach.Add(s);
                db.SaveChanges();
            }
        }

        public void Update(Sach s)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.Entry(s).State = EntityState.Modified;
                db.SaveChanges();
            }
        }

        public bool Delete(string ma)
        {
            using (var db = new ModelsQLSachDB())
            {
                var s = db.Sach.Find(ma);
                if (s == null) return false;
                db.Sach.Remove(s);
                db.SaveChanges();
                return true;
            }
        }

        public List<Sach> Search(string keyword)
        {
            using (var db = new ModelsQLSachDB())
            {
                if (string.IsNullOrWhiteSpace(keyword))
                    return GetAll();

                keyword = keyword.Trim().ToLower();
                return db.Sach.Include(s => s.LoaiSach)
                              .Where(s =>
                                    s.MaSach.ToLower().Contains(keyword) ||
                                    s.TenSach.ToLower().Contains(keyword) ||
                                    (s.NamXB.HasValue && s.NamXB.Value.ToString().Contains(keyword)))
                              .OrderByDescending(s => s.NamXB)
                              .ToList();
            }
        }
    }
}
