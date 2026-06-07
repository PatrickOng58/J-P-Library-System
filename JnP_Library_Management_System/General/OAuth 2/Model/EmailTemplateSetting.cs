namespace JnP_Library_Management_System.General.OAuth_2.Model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class EmailTemplateSetting
    {
        [Key]
        public int TemplateID { get; set; }

        [Required]
        [StringLength(100)]
        public string TemplateName { get; set; }

        [Required]
        [StringLength(50)]
        public string TemplateKey { get; set; }

        public string Subject { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        public string Footer { get; set; }

        public DateTime LastUpdated { get; set; }
    }
}
