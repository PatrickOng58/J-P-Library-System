using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace JnP_Library_Management_System.LoginHandler.Model
{
    public class UserAccountDetailDbContext : DbContext
    {
        public UserAccountDetailDbContext()
            : base("name=UserAccountDetails")
        {
        }

        public DbSet<UserAccountDetail> _UserAccountDetail { get; set; }

    }
}
