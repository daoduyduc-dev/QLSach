using System.Data.Entity;

namespace QLSach.DAL.Models
{
    public partial class ModelsQLSachDB : DbContext
    {
        public ModelsQLSachDB()
            : base("name=ModelQLSachDB")
        {
        }

        public virtual DbSet<LoaiSach> LoaiSach { get; set; }
        public virtual DbSet<Sach> Sach { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Sach>()
                .Property(e => e.MaSach)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
