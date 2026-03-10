using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KZMS.Adminstrator.Model
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        [Required(ErrorMessage = "First Name is Required")]
        public string FirstName { get; set; }
        [Required(ErrorMessage = "Last Name is Required")]
        public string LastName { get; set; }
        [Required(ErrorMessage = "Initials is Required")]
        public string Initials { get; set; }
        [Required(ErrorMessage = "Title is Required")]
        public string? Title { get; set; }
        [Required(ErrorMessage = "Gender is Required")]
        public string? Gender { get; set; }
        [Required(ErrorMessage = "Occupation is Required")]
        public string? Occupation { get; set; }
        [Required(ErrorMessage = "Phone is Required")]
        public string? Phone { get; set; }
        [Required]
        [RegularExpression("^[a-z0-9]+@[a-zA-Z0-9]+\\.[a-zA-Z]{2,}$", ErrorMessage = "Example. johndoe06@gmail.com. Must " +
        "contain @ sign after local name and end with . followed by top-level domain ")]
        public string? Email { get; set; }
        [Required]
        [DataType(DataType.Password)]

        public string? Password { get; set; }
     
        public byte[]? Picture { get; set; }
      
    }
}
