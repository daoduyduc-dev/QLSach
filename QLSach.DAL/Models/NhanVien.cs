using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLSach.DAL.Models
{
    [Table("NhanVien")]
    public partial class NhanVien
    {
        [Key]
        public int MaNV { get; set; }

        [Required, StringLength(100)]
        public string HoTen { get; set; }

        [StringLength(50)]
        public string ChucVu { get; set; }

        [StringLength(20)]
        public string SDT { get; set; }
    }
}
