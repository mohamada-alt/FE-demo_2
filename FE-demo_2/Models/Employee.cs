using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Demo2.Models
{
    public class Employee
    {

        public int Id { get; set; }
        [Column(TypeName = "varchar")]
        [MaxLength(10)]
        [MinLength(3)]
        [StringLength(10, MinimumLength = 3, ErrorMessage = "")]
        [Length(3, 10)]
        public string? Name { get; set; }
        [Required]
        [DataType(DataType.Currency)]
        [DefaultValue(5000)]
        public decimal salary { get; set; }
        [Range(18, 65)]
        [AllowedValues(24, 25, 26, 27, 28)]
        [DeniedValues(29, 30, 31)]
        public int Age { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [NotMapped]
        public string Test { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
        public string address { get; set; }

    }
}
