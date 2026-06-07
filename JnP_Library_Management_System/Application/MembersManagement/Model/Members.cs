namespace JnP_Library_Management_System.MembersManagement.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Members")]
    public class Members
    {
        [Key]
        public int MemberID { get; set; }

        [Required]
        [StringLength(20)]
        public string MemberCode { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(20)]
        public string ICNumber { get; set; }

        [Column(TypeName = "date")]
        public DateTime DateOfBirth { get; set; }

        [StringLength(8)]
        public string Gender { get; set; }

        [StringLength(100)]
        public string Email { get; set; }

        [StringLength(20)]
        public string PhoneNo { get; set; }

        [StringLength(255)]
        public string Address { get; set; }

        [Column(TypeName = "date")]
        public DateTime JoinDate { get; set; }

        public DateTime? CreatedAt { get; set; }

        [StringLength(20)]
        public string Status { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
