using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Models
{
    public class SchoolResponse
    {

        public int SchoolId { get; set; }
        [Required(ErrorMessage = "Please Enter Name")]
        public string? Name { get; set; }
        public string? Email { get; set; }
        public int Schooldetalis { get; set; }

    }
}
