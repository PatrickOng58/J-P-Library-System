namespace JnP_Library_Management_System.FinesManagemnt.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Fine
    {
        public int FineID { get; set; }

        public int IssueID { get; set; }

        [Required]
        [StringLength(20)]
        public string MemberCode { get; set; }

        [Required]
        [StringLength(20)]
        public string FineType { get; set; }

        public decimal Amount { get; set; }

        public DateTime PenaltyDate { get; set; }

        [Required]
        [StringLength(1)]
        public string IsPaid { get; set; }

        [StringLength(255)]
        public string Remarks { get; set; }

        public DateTime? PaymentDate { get; set; }
    }
}
