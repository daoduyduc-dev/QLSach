using QLSach.DAL.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace QLSach.DAL
{
    public class PhieuMuonDAL
    {
        public List<PhieuMuon> GetAll()
        {
            using (var db = new ModelsQLSachDB())
            {
                return db.PhieuMuon
                    .Include(p => p.DocGia)
                    .Include(p => p.NhanVien)
                    .Include(p => p.ChiTietPhieuMuons.Select(c => c.Sach))
                    .ToList();
            }
        }

        public PhieuMuon Find(int maPhieu)
        {
            using (var db = new ModelsQLSachDB())
                return db.PhieuMuon.Include(p => p.ChiTietPhieuMuons.Select(c => c.Sach))
                                   .FirstOrDefault(p => p.MaPhieu == maPhieu);
        }

        public void Add(PhieuMuon pm)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.PhieuMuon.Add(pm);
                db.SaveChanges();
            }
        }

        public void Update(PhieuMuon pm)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.Entry(pm).State = EntityState.Modified;
                db.SaveChanges();
            }
        }

        public void Delete(int maPhieu)
        {
            using (var db = new ModelsQLSachDB())
            {
                var pm = db.PhieuMuon.Include(p => p.ChiTietPhieuMuons)
                                     .FirstOrDefault(p => p.MaPhieu == maPhieu);
                if (pm != null)
                {
                    db.ChiTietPhieuMuon.RemoveRange(pm.ChiTietPhieuMuons);
                    db.PhieuMuon.Remove(pm);
                    db.SaveChanges();
                }
            }
        }
    }
}
