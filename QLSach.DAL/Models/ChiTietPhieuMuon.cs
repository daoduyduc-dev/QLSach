using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLSach.DAL.Models
{
    [Table("ChiTietPhieuMuon")]
    public partial class ChiTietPhieuMuon
    {
        [Key, Column(Order = 0)]
        public int MaPhieu { get; set; }

        [Key, Column(Order = 1)]
        [StringLength(6)]
        public string MaSach { get; set; }

        [ForeignKey("MaPhieu")]
        public virtual PhieuMuon PhieuMuon { get; set; }

        [ForeignKey("MaSach")]
        public virtual Sach Sach { get; set; }
    }
}
