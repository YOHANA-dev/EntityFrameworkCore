using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkCore.Models
{
    // ممكن مكان  Model اكتب Entity or DominEntity or POCO Class


    internal class Employee
    {
        // Mapping by Convention 
        // يعنى بيحصل لوحده بدون ما انا ادخل 

        public int Id { get; set; }
        // Id => Public Numeric Property Name as [id , User id]
        // Automatecally Assumed to be {Primary Key} 
        public string? Name { get; set; }
        // Nullable Reference type
        // string => Mappin to nvarchar(Max) => Allow Null
        public decimal Salary { get; set; }
        // Value type 
        // not Allow Null
        // decimal => Mapping to decimal(18,2)
        public int Age { get; set; }
        // Value type 
        // not Allow Null
        // int => Mapping to int  


        #region Navigation Property 



        //// Navigation Property 
        //// 1 to 1 من نفسها 

        //// FK
        //[ForeignKey(nameof(ManagerDep))]
        //public int ManagerDepId { get; set; }

        // public Department ManagerDep { get; set; } = null!; // Total
        //// null!; عملت دى علشان اشيل العلامه الخضراء الى تحت كلمهManagerDep 
        #endregion

        #region fluent APIs

        //[InverseProperty(nameof(Department.Manager ))]
        //public Department ManagerDep { get; set; } = null!;


        //// One to Many Relationship  

        ////FK
        //[ForeignKey("EmployeeDepartment")]
        //public int EmpDepId { get; set; }

        //[InverseProperty(nameof(Department.Employees))]
        //public Department EmployeeDepartment { get; set; } = null!;
        //// خلى بالك انت لو سبتها كده هيعتبرها 1:1

        [ForeignKey(nameof(EmployeeDepartment))]
        public int? EmpDepId { get; set; }

        [InverseProperty(nameof(Department.Employees))]
        public Department EmployeeDepartment { get; set; } = null!;
        #endregion
    }


}
