//using EntityFrameworkCore.Context;
//using EntityFrameworkCore.Models;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Text.Json;
//using System.Text.Json.Serialization;
//using System.Threading.Tasks;

//namespace EntityFrameworkCore.Data
//{
//    internal class CompanyDbContextSeed
//    {
//        public static bool Seed(CompanyDbContextSeed DbContext)
//        {
//            /// Table Employee 

//            if(!DbContext.Employees.Any())
//            {
//                var EmpsData = File.ReadAllText("Files\\employees.json");

//                var Employees = JsonSerializer.Deserialize<List<Employee>>(EmpsData);

//                // Add Employees
//                if (Employees.Count > 0)
//                {
//                    DbContext.AddRange(Employees);
//                    DbContext.SaveChanges();

//                }
//            }
//            return true;

//        }
//    }
//}

using EntityFrameworkCore.Context;
using EntityFrameworkCore.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace EntityFrameworkCore.Data
{
    internal class CompanyDbContextSeed
    {
        public static bool Seed(CompanyDBContext DbContext)
        {
            // Table Employee 
            try
            {
                if (!DbContext.Employees.Any())
                {
                    var EmpsData = File.ReadAllText("Files\\employees.json");

                    var Employees = JsonSerializer.Deserialize<List<Employee>>(EmpsData);

                    // Add Employees
                    if (Employees.Count > 0)
                    {
                        DbContext.AddRange(Employees);
                        DbContext.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception)
            {

                return false;
            }
            
        }
    }
}
