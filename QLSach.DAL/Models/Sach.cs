namespace QLSach.DAL.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Sach")]
    public partial class Sach
    {
        [Key]
        [StringLength(6)]
        public string MaSach { get; set; }

        [StringLength(200)]
        public string TenSach { get; set; }

        public int? NamXB { get; set; }

        public int? MaLoai { get; set; }

        [StringLength(255)]
        public string HinhAnh { get; set; }  // <-- NEW

        public virtual LoaiSach LoaiSach { get; set; }
    }
}
