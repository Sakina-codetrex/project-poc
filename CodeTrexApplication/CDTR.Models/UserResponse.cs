using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CDTR.Models
{
    public class UserResponse
    {
        public int UserId { get; set; }
        [Required(ErrorMessage = "Please Enter Name")]
        public string? Name { get; set; }
        public string? Email { get; set; }
        public int Age { get; set; }



        public class UserRequest
        {

            [Required(ErrorMessage = "Please Enter Name")]
            public string Name { get; set; }
            public string Email { get; set; }
            public int Age { get; set; }

        }


    }
}



