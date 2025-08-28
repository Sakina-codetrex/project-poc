using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Models
{
    public class EmployeeResponse
    {
        public int EmployeeId { get; set; }
        [Required(ErrorMessage = "Please Enter Name")]
        public string? Name { get; set; }
        public string? Email { get; set; }
        public int Age { get; set; }

    }
}
