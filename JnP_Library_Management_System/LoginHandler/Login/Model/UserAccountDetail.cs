namespace JnP_Library_Management_System.LoginHandler.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public class UserAccountDetail
    {
        [Key]
        public int User_ID { get; set; }

        [Required]
        [StringLength(100)]
        public string User_Name { get; set; }

        [Required]
        [StringLength(255)]
        public string Password { get; set; }

        public DateTime? Last_Login { get; set; }

        public DateTime? Last_LogOut { get; set; }

        [Required]
        [StringLength(30)]
        public string Role { get; set; }

        [NotMapped]
        [StringLength(255)]
        public string Confirm_Password { get; set; }
    }
}
