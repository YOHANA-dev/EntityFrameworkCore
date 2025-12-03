using EntityFrameworkCore.Context;
using EntityFrameworkCore.Data;
using EntityFrameworkCore.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using CompanyDBContext dbContext = new CompanyDBContext();

                
            #region Session 01



            #region Entity Faramework Core
            /*
             * Features :-
             *        - Object Relational Mapper [ORM] => Full ORM
             *        - Auto Tracker
             *        - Support Migrations 
             *        - Support LINQ
             *        - Cross Platform
             *        - Support Multiple Databases
             *        
             *        
             * Disadvantages :-
             *         - Performance  (Auto Tracker)
             *         - Complexity 
             *         
             */


            #endregion
            //
            #region ADO.NET
            /*
             * Features:-
             *       - Low Level Framework 
             *       - No Tracking => Faster
             *       - Manual Connection
             *       
             * Disadvantages :-      
             *       - Direct Access to SQL 
             *       
             */


            #endregion

            #region Dapper

            /*
             * Features:-
             *       - Lightweight for Simple , Small , Projects
             *       - No Tracker 
             *       - No Migration 
             *       - Simple API => (Dapper)
             *       - Faster
             *       - easy to Use
             *       - Micro ORM
             *             Limited Features
  
             * Disadvantages :-      
             *       - Direct Access to SQL 
             */

            #endregion

            #region DB Context
            // طريقه رقم 1
            //CompanyDBContext dBContext = new CompanyDBContext();
            //// open Connection with Database 

            //// close Connection 
            //try
            //{

            //}
            //finally
            //{

            //    dBContext.Dispose();
            //    // close Conection => used method Dispose()
            //    // Dispose() مساوله انها تقفل الاتصال ب داتا بيز
            //    //    finally دى دايما هتتنفذ


            //}

            /*
            * الطريقه ى مش مفضله 
            * انا عايز لما اخرج من ال     static void Main(string[] args)
            * يعمل Dispose() لوحده
            */

            // طريقه رقم 2 



            #endregion

            #region Migrations


            // using معناها لما الابليكيشن يخرج من ال static void Main(string[] args)
            // الDispose() لوحده 
            /*
             * انت عندك طريقتين علشان تعمل 
             * Migrate();
             * طريقه رقم 1 فى Main 
             *  dbContext.Database.Migrate(); زى كده بس دى مش صح 
             *  
             *  طريقه رقم 2 
             *  انك تنزل الPackage 
             *  'EntityFrameworkCore.Tools'
             *  
             *  بعد كده تيجى فاتح ال Package Manager
             *  PM> Add-Migration -Name "InitialCreate" -Context "CompanyDBContext"
             *  
             *  
             *  // to Apply Database in SQL Server Management Studio
             *  
             *  // PM> Update-Database -Context "CompanyDBContext"
             *  
             * 
             * 
             */
            //   dbContext.Database.Migrate();

            // Update Database
            // هتنفذه فى Package Manager Console


            #endregion

            #endregion
                  
            #region Session 02

            #region Query Object Model

            #region Add Data 


            //   using CompanyDBContext dbContext1 = new CompanyDBContext(); // open Connection Database


            //  #region Add New Recorde


            //  // Query Object Model


            //  Employee emp01 = new Employee()
            //  {
            //      Id = 1,
            //      Name = "Hossam",
            //      Salary = 1500,
            //      Age = 24


            //  };
            ////  Console.WriteLine(dbContext1.Entry<Employee>(emp01).State); // Detacched

            //  // Add emp01 to Tabole Employees in Database
            //  // 
            //  // 1)
            //  dbContext1.Employees.Add(emp01); // Add to Memory => State [Added]
            //  // 2)
            //  dbContext.Set<Employee>().Add(emp01); // Add to Memory => State [Added]
            //  // 3)
            //  dbContext1.Add(emp01); // Add to Memory => State [Added]

            //  //dbContext1.Entry<Employee>(emp01).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            //  Console.WriteLine(dbContext1.Entry<Employee>(emp01).State ); // Added

            //  // Save Changes() => Apply to Database

            //  dbContext1.SaveChanges(); // Apply to Database  

            // /*
            //  //using (var db = new CompanyDBContext()
            //  //)
            //  //{
            //  //    db.Database.EnsureCreated();  // يتأكد إن CompanyRoute اتعملت

            //  //    var emp02 = new Employee()
            //  //    {
            //  //        Name = "Ahmed",
            //  //        Salary = 1500,
            //  //        Age = 30
            //  //    };

            //  //    db.Employees.Add(emp02);
            //  //    db.SaveChanges();

            //  //    Console.WriteLine($" Employee Added with ID: {emp02.Id}");
            //  //}

            //  */



            #endregion

            #region Select Data 

            //var emp01 = dbContext1.Employees.FirstOrDefault(E => E.Id == 1);

            ///*
            // * ده
            // * 
            // *  var emp01 = dbContext1.Employees.FirstOrDefault(E => E.Id == 1);
            // *  
            // * هو هو ده فى Database
            // * 
            // * Select Top(1)
            // * From Employees
            // * where Id = 1
            // */
            //if (emp01 != null)
            //{

            //    Console.WriteLine($"ID : {emp01.Id} \n Name : {emp01.Name} \n Salary : {emp01.Salary}  ");
            //}


            #endregion

            #region UpDate Data

            //var emp01 = dbContext1.Employees.FirstOrDefault(E => E.Id == 1);

            //if (emp01 != null)
            //{
            //    emp01.Name = "Andrew";
            //    Console.WriteLine(dbContext1.Entry<Employee>(emp01).State); // Modified 

            //    Console.WriteLine($"ID : {emp01.Id} \n Name : {emp01.Name} \n Salary : {emp01.Salary}  ");

            //    // اهم حاجه لازم تقله 
            //    //    dbContext1.SaveChanges();
            //    dbContext1.SaveChanges();

            //}

            #endregion

            #region Remove Data From Table = Delete

            //var emp01 = dbContext1.Employees.FirstOrDefault(E => E.Id == 2);

            //if (emp01 != null)
            //{
            //    // dbContext1.Employees.Remove(emp01);
            //    dbContext1.Remove(emp01);
            //    Console.WriteLine(dbContext1.Entry<Employee>(emp01).State); // Deleted

            //    dbContext1.SaveChanges();


            //}

            #endregion

            #endregion

            #region Relationships Between Classes

            /*
             * You Can Make Relation Between 2 Table in 3 Ways
             *      1. Navigation Property
             *      2. Fluent APIs
             *      3. By Convention  // دى مش حلوه خالص خالص 
             * 
             */


            #endregion

            #endregion

            #region Session 03

            #region One to Many RS

            // Employee Must Wark in Department , Departments Must Has Many Employees 

            #endregion

            #region Many to Many RS

            // Students Has Many Courses => M:M
            // Courses Have Many Student => M:M



            #endregion

            #region Data Seed
            /*
             *   If you want to seed Data to your Database Through EF Core 
             *  
             *  3 Ways
             *       1- Manual Data Seeding
             *       2- Migration Data Seeding
             *       3- Dynamic Data Seeding
             */

            #region Manual Data Seeding

            //Department Dep01 = new Department()
            //{
            //    DepName = "HR"

            //};

            //dbContext.Add(Dep01);
            //dbContext.SaveChanges();


            //List<Department> departments = new List<Department>()
            //{
            //    new Department () {DepName = "IT"},
            //    new Department () {DepName = "IT"},
            //    new Department () {DepName = "Dev"},
            //    new Department () {DepName = "Sles"},
            //    new Department () {DepName = "Testing"}

            //};

            //dbContext.AddRange(departments);
            //dbContext.SaveChanges();



            #endregion

            #region Migration Data Seeding

            // Seed Data Though Migration
            // بعملها فى 
            // Method OnModelcreate


            #endregion


            #region Dynamic Data Seeding 

            //bool Flag = CompanyDbContextSeed.Seed(dbContext);

            //if (Flag)
            //{
            //    Console.WriteLine("Data Seed Done :D");
            //}
            //else
            //{
            //    Console.WriteLine("Flag : not Done");
            //}

            #endregion




            #endregion

            #region Loading Related Data 

            #region Defult Navigational Property

            //var Emp01 = dbContext.Employees.FirstOrDefault(E=>E.Id == 5);
            //if (Emp01 != null)
            //{
            //    Console.WriteLine($"Employee Name : {Emp01.Name}");
            //    Console.WriteLine($"Department Name : {Emp01.EmpDepId}");
            //    Console.WriteLine($"Department Name : {Emp01.EmployeeDepartment?.DepName}"); // Related Data


            //}

            ///*
            // * Select 
            // * From Employees E , Departments D
            // * Where D.Id = E.DeptId 
            // */

            //var EmpDept = (from D in dbContext.Departments
            //               where D.DepId == Emp01.EmpDepId
            //               select D).FirstOrDefault();

            //Console.WriteLine($"Department Name : {EmpDept?.DepName}");

            #endregion

            #region Eager Loading

            //var Emp01 = dbContext.Employees.Include(E=>E.EmployeeDepartment).FirstOrDefault(E => E.Id == 4);
            //if (Emp01 != null)
            //{
            //    Console.WriteLine($"Employee Name : {Emp01.Name}");
            //    Console.WriteLine($"Department Name : {Emp01.EmpDepId}");
            //    Console.WriteLine($"Department Name : {Emp01.EmployeeDepartment?.DepName}"); // Related Data [Inner Join]


            //}

            //Console.WriteLine("---------------------------");
            //// Get Employee with Id = 6 And Department wich is Managed By This Employee

            //var EmpManager = dbContext.Employees.Include(E => E.EmployeeDepartment).FirstOrDefault(E => E.Id == 6);
            //if (EmpManager != null)
            //{
            //    Console.WriteLine($"Emp Name : {EmpManager.Name} ");
            //    Console.WriteLine($"Department Id : {EmpManager.EmployeeDepartment?.DepId}"); // Related Data [Inner Join]

            //}




            #endregion

            #region Explicit Loading

            // Manual Loading 
            // Tow Request 
            // First Request => Retrieve Data 
            // Second Request => Retrieve Related Data 

            #region Example 01

            //var Emp01 = dbContext.Employees.FirstOrDefault(e => e.Id == 5);

            //if (Emp01 != null)
            //{

            //    Console.WriteLine($"Emp name : {Emp01.Name}");
            //    Console.WriteLine($"Dept ID :{Emp01.EmpDepId}");
            //    // DepartmentName
            //    // Explicit 

            //    dbContext.Entry(Emp01).Reference(e => e.EmployeeDepartment).Load();
            //    // Reference () => Allowed with ONE Navigational Property 

            //    Console.WriteLine($"Dept Name :{Emp01.EmployeeDepartment.DepName}");

            //}


            #endregion

            #region Exanple 02

            //// Get Deprtment and Employees Work on it 

            //var Dep01 = dbContext.Departments.FirstOrDefault(D => D.DepId == 3);

            //if (Dep01 != null)
            //{
            //    Console.WriteLine(Dep01.DepName);

            //    // Explicit Loading => Another Request
            //    // Collection() => Many Relationship

            //    dbContext.Entry(Dep01).Collection(d => d.Employees).Load();

            //    foreach (var item in Dep01.Employees)

            //    {
            //        Console.WriteLine($"  {item.Name}");
            //    }

            //}


            #endregion

            #endregion






            #endregion


            #endregion

            #region Session 04

            #region Lazy Loading 

            /*
             * Enable Lazy Loading 
             *      1. install Package (Microsoft.EntityFrameworkCore.Proxies)
             *      2. Configure this Package in Dbcontext Class 
             *      3.Add Virtual to Navigation Proerties and (Clsses => Public)
             * 
             */
            #endregion

            #region Join Category [LINQ]

            #region Get Department that Has Employees

            // Inner Join 
            /*
             * Select E.Id , E.Name , D.DepId , D.DepName
             * from Employee E , Department D
             * Where D.DepId == E.DepartmentId
             * 
             */

            //var Result = dbContext.Departments.Join(dbContext.Employees,
            //                                        D=> D.DepId,
            //                                        E=>E.EmployeeDepartment,
            //                                        (D , E) => new 
            //                                        {
            //                                             EmpID = E.Id,
            //                                             EmpName = E.Name,
            //                                             DepID = D.DepId,
            //                                             DepName = D.DepName
            //                                        });

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}


            // Query Syntax

            //var result = from d in dbContext.Departments
            //             join e in dbContext.Employees
            //             on d.DepId equals e.EmployeeDepartment
            //             select new
            //             {
            //                 EmpID = e.Id,
            //                 EmpName = e.Name,
            //                 DepID = d.DepId,
            //                 DepName = d.DepName
            //             };

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //}

            #region Get Department and Manager 

            #endregion



            #endregion

            #region Group Join - Left Oulter Join

            // Get All Department that Has Employee OR Not 
            //var Result = dbContext.Departments.GroupJoin(dbContext.Employees,
            //                                             D => D.DepId,
            //                                             E => E.EmployeeDepartment,
            //                                             (D, E) => new
            //                                             {
            //                                                 Department = D,
            //                                                 Employee = E
            //                                             });


            //foreach (var dept in Result)
            //{
            //    Console.WriteLine($"DeptID : {dept.Department.DepId} _ DeptName : {dept.Department.DepName}");
            //    foreach (var emp in dept.Employee)
            //    {
            //        Console.WriteLine($"            {emp.Name}");

            //    }
            //}


            #endregion

            #endregion


            #region Right Oulter Join 

            //var rightJoin = from e in dbContext.Employees
            //                join d in dbContext.Departments
            //                on e.EmployeeDepartment equals d.DepId into deptGroup
            //                from d in deptGroup.DefaultIfEmpty()
            //                select new
            //                {
            //                    EmpID = e.Id,
            //                    EmpName = e.Name,
            //                    DepID = d != null ? d.DepId : 0,
            //                    DepName = d != null ? d.DepName : "No Department"
            //                };

            //foreach (var item in rightJoin)
            //{
            //    Console.WriteLine($"EmpID: {item.EmpID}, EmpName: {item.EmpName}, DeptID: {item.DepID}, DeptName: {item.DepName}");
            //}


            #endregion

            #region Cross Join

            //var crossJoin = from d in dbContext.Departments
            //                from e in dbContext.Employees
            //                select new
            //                {
            //                    DepID = d.DepId,
            //                    DepName = d.DepName,
            //                    EmpID = e.Id,
            //                    EmpName = e.Name
            //                };

            //foreach (var item in crossJoin)
            //{
            //    Console.WriteLine($"Dept: {item.DepName} - Emp: {item.EmpName}");
            //}


            #endregion


            #endregion

        }


    }
}
