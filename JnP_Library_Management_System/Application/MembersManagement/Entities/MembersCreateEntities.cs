using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace JnP_Library_Management_System.MembersManagement.Model
{
    public partial class MembersCreateEntities : DbContext
    {
        public MembersCreateEntities()
            : base("name=MembersData")
        {
        }

        public virtual DbSet<Members> _MemberData { get; set; }

        //protected override void OnModelCreating(DbModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<MEMBER>()
        //        .Property(e => e.MemberCode)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<MEMBER>()
        //        .Property(e => e.ICNumber)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<MEMBER>()
        //        .Property(e => e.Gender)
        //        .IsFixedLength()
        //        .IsUnicode(false);

        //    modelBuilder.Entity<MEMBER>()
        //        .Property(e => e.Email)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<MEMBER>()
        //        .Property(e => e.PhoneNo)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<MEMBER>()
        //        .Property(e => e.Status)
        //        .IsUnicode(false);
        //}
    }
}
