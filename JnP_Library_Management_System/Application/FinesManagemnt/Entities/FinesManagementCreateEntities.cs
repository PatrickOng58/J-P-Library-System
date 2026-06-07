using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace JnP_Library_Management_System.FinesManagemnt.Entities
{
    public partial class FinesManagementCreateEntities : DbContext
    {
        public FinesManagementCreateEntities()
            : base("name=FinesManagementCreateEntities1")
        {
        }

        public virtual DbSet<Fine> Fines { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Fine>()
                .Property(e => e.MemberCode)
                .IsUnicode(false);

            modelBuilder.Entity<Fine>()
                .Property(e => e.FineType)
                .IsUnicode(false);

            modelBuilder.Entity<Fine>()
                .Property(e => e.Amount)
                .HasPrecision(10, 2);

            //modelBuilder.Entity<Fine>()
            //    .Property(e => e.IsPaid)
            //    .IsFixedLength()
            //    .IsUnicode(false);
        }
    }
}
