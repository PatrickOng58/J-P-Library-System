using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace JnP_Library_Management_System.BooksManagement.Model
{
    public partial class BooksDetailsEntities : DbContext
    {
        public BooksDetailsEntities()
            : base("name=Books")
        {
        }

        public DbSet<Book> _Books { get; set; }

        //protected override void OnModelCreating(DbModelBuilder modelBuilder)
        //{
        //    modelBuilder.Entity<BOOK>()
        //        .Property(e => e.ISBN)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<BOOK>()
        //        .Property(e => e.Category)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<BOOK>()
        //        .Property(e => e.Language)
        //        .IsUnicode(false);

        //    modelBuilder.Entity<BOOK>()
        //        .Property(e => e.Location)
        //        .IsUnicode(false);
        //}
    }
}
