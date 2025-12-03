using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkCore.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Navigational Prorerty M to M with Student 

        public ICollection<Student> Students { get; set; }

    }
}
