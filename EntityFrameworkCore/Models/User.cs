using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkCore.Models
{
    internal class User
    {
        [Key]
        public int SSN { get; set; } // SSN is Primary Key , with Constraint(1,1)

        [Required]
        [Column("UserName", TypeName = "varchar(50)")]
        [MinLength(60, ErrorMessage = "dnwibnrbrn")]

        public string Name { get; set; }

        [Required]
        [Range(18, 70)]

        public int Age { get; set; }

        [Phone]
        [DataType(DataType.PhoneNumber)]
        public string PhoneNumber { get; set; }

        [NotMapped]
        public int MyProperty { get; set; }
    }
}
