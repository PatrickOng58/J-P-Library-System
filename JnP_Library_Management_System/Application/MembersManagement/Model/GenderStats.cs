using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JnP_Library_Management_System.MembersManagement.Model
{
    public class GenderStats
    {
        public string Gender { get; set; }
        public int Total { get; set; }
    }
}
