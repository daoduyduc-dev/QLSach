using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLSach.DAL.Models
{
    [Table("PhieuMuon")]
    public partial class PhieuMuon
    {
        [Key]
        public int MaPhieu { get; set; }

        public int MaDG { get; set; }
        public int MaNV { get; set; }

        public DateTime NgayMuon { get; set; }
        public DateTime? NgayTra { get; set; }

        [StringLength(50)]
        public string TrangThai { get; set; }

        [ForeignKey("MaDG")]
        public virtual DocGia DocGia { get; set; }

        [ForeignKey("MaNV")]
        public virtual NhanVien NhanVien { get; set; }

        public virtual ICollection<ChiTietPhieuMuon> ChiTietPhieuMuons { get; set; } = new HashSet<ChiTietPhieuMuon>();
    }
}
