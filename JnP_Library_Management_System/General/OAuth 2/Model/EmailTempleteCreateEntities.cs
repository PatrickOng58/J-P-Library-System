using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace JnP_Library_Management_System.General.OAuth_2.Model
{
    public partial class EmailTempleteCreateEntities : DbContext
    {
        public EmailTempleteCreateEntities()
            : base("name=EmailTempleteCreateEntities")
        {
        }

        public virtual DbSet<EmailTemplateSetting> p_EmailTemplateSettings { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmailTemplateSetting>().ToTable("EmailTemplateSettings"); 
        }
    }
}
