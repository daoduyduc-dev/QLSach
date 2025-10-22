using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLSach.DAL.Models
{
    [Table("UserAccount")]
    public partial class UserAccount
    {
        [Key]
        public int UserID { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; }

        [Required, StringLength(100)]
        public string Password { get; set; }

        [StringLength(50)]
        public string Role { get; set; }
    }
}
