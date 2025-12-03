using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkCore.Models
{
    [PrimaryKey(nameof(DepId))]
    internal class Department
    {
        [Key]
        public int DepId { get; set; }
        [Required]
        [Column (TypeName ="varchar(70)")]
        public string DepName { get; set; }

        #region Navigational property 
        //public Employee? Manager { get; set; } = null!; // Navigation property || Partial => (?)

        #endregion

        #region Fluent APIs

        // FK
        // public int ManagerId { get; set; }
        //[InverseProperty(nameof(Employee.ManagerDep))]
        //public Employee? Manager { get; set; } = null!;

        // One to Many Relaationship

        // public Employee Employees { get; set; } = null!; // => 1:1

        [InverseProperty(nameof( Employee.EmployeeDepartment))]
        public ICollection<Employee> Employees { get; set; } = new HashSet<Employee>(); // =>  1: M 



        #endregion


    }
}
