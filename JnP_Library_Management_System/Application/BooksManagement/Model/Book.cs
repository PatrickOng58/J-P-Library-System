namespace JnP_Library_Management_System.BooksManagement.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Books")]
    public class Book
    {
        [Key]
        public int BookID { get; set; }

        [Required]
        [StringLength(20)]
        public string ISBN { get; set; }

        [Required]
        [StringLength(250)]
        public string Title { get; set; }

        [StringLength(150)]
        public string Author { get; set; }

        [StringLength(150)]
        public string Publisher { get; set; }

        public int? PublishedYear { get; set; }

        [StringLength(50)]
        public string Category { get; set; }

        [StringLength(50)]
        public string Language { get; set; }

        public int TotalCopies { get; set; }

        public int AvailableCopies { get; set; }

        [Required]
        [StringLength(50)]
        public string Location { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
