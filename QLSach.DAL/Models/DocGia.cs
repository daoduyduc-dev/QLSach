using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLSach.DAL.Models
{
    [Table("DocGia")]
    public partial class DocGia
    {
        [Key]
        public int MaDG { get; set; }

        [Required, StringLength(100)]
        public string HoTen { get; set; }

        public DateTime? NgaySinh { get; set; }

        [StringLength(200)]
        public string DiaChi { get; set; }

        [StringLength(20)]
        public string SDT { get; set; }
    }
}
