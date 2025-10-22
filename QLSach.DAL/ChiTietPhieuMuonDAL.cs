using QLSach.DAL.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace QLSach.DAL
{
    public class ChiTietPhieuMuonDAL
    {
        public List<ChiTietPhieuMuon> GetByPhieu(int maPhieu)
        {
            using (var db = new ModelsQLSachDB())
            {
                return db.ChiTietPhieuMuon
                    .Include(c => c.Sach)
                    .Where(c => c.MaPhieu == maPhieu)
                    .ToList();
            }
        }

        public void Add(ChiTietPhieuMuon ct)
        {
            using (var db = new ModelsQLSachDB())
            {
                db.ChiTietPhieuMuon.Add(ct);
                db.SaveChanges();
            }
        }

        public void Delete(int maPhieu, string maSach)
        {
            using (var db = new ModelsQLSachDB())
            {
                var ct = db.ChiTietPhieuMuon.FirstOrDefault(c => c.MaPhieu == maPhieu && c.MaSach == maSach);
                if (ct != null)
                {
                    db.ChiTietPhieuMuon.Remove(ct);
                    db.SaveChanges();
                }
            }
        }
    }
}
