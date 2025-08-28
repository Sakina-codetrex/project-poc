using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Models
{
    public class CollageRequest
    {

        [Required(ErrorMessage = "Please Enter Name")]
        public string Name { get; set; }
        public string Email { get; set; }
        public int CollageDetalis { get; set; }
    }
}
