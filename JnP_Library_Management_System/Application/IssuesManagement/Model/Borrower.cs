namespace JnP_Library_Management_System.IssuesManagement.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Borrower
    {
        [Key]
        public int IssueID { get; set; }

        public DateTime IssueDate { get; set; }

        [Required]
        [StringLength(20)]
        public string MemberCode { get; set; }

        [Required]
        [StringLength(20)]
        public string ISBN { get; set; }

        [Column(TypeName = "date")]
        public DateTime DueDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ReturnDate { get; set; }

        public int EstimatedDaysBorrowed { get; set; }

        public int? ActualDaysBorrowed { get; set; }

        [StringLength(255)]
        public string Remarks { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
