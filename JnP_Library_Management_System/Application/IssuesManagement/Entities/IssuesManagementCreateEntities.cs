using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace JnP_Library_Management_System.IssuesManagement.Entities
{
    public partial class IssuesManagementCreateEntities : DbContext
    {
        public IssuesManagementCreateEntities()
            : base("name=IssuesManagementCreateEntities2")
        {
        }

        public virtual DbSet<Borrower> _Borrowers { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Borrower>()
                .Property(e => e.MemberCode)
                .IsUnicode(false);

            modelBuilder.Entity<Borrower>()
                .Property(e => e.ISBN)
                .IsUnicode(false);

            modelBuilder.Entity<Borrower>()
                .Property(e => e.Remarks)
                .IsUnicode(false);

            modelBuilder.Entity<Borrower>()
                .Property(e => e.Status)
                .IsUnicode(false);
        }
    }
}
