using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkCore.Models
{
    internal class Student
    {

        public int Id { get; set; }
        public string Name { get; set; }

        // Navigational Property With Course

        public ICollection<Course> Courses { get; set; }

    }
}
