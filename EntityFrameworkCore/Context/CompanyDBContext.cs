using EntityFrameworkCore.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace EntityFrameworkCore.Context
{
    internal class CompanyDBContext : DbContext

    {
        // When You Create new Class 'DbContext'
        // لازم تنزله الاول عن طريق
        //  Microsoft.EntityFramework.sql server

        public CompanyDBContext() : base()
        {
            // الكونستركتور ده موجود كده كده لوحده
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // connect Between ConsoleApp => Data base 
            // optionsBuilder.UseSqlServer("Data Source = . ; Initial Catalog = CompanyRoute ; Integrated Security = true  ");
            optionsBuilder.UseSqlServer("Server = . ; Database  = CompanyRoute ;Trusted_Connection = true ;TrustServerCertificate = true  ")
                                         .UseLazyLoadingProxies(); // Enable for Lazy Loading 


        }



        #region session 2

        #region Fluent API
        // Apply Mapping with Fluent APIS you must be Override Method 'OnModelCreating'

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    // طريقه رقم 1

        //    // // Primary Key 
        //    // modelBuilder.Entity<Employee>().HasKey(E => E.Id);

        //    // // Constrain for Primary Key 
        //    // modelBuilder.Entity<Employee>()
        //    //     .Property(E => E.Id)
        //    //     .UseIdentityColumn(10, 10); // Add Constrain 

        //    // // Deny Constrain 
        //    // modelBuilder.Entity<Employee>()
        //    //             .Property(E => E.Id)
        //    //             .ValueGeneratedNever();

        //    // // لتغيير اسم ال Column 
        //    // modelBuilder.Entity<Employee>()
        //    //     .Property(N => N.Name)
        //    //     .HasColumnName("EmployeeName");

        //    // // Change Data Type

        //    // modelBuilder.Entity<Employee>()
        //    // .Property(N => N.Name)
        //    // //.HasColumnType("Varchar"); 
        //    // // => خلى بالك انت كده هيتاعمل على انه 
        //    // // varchar(1) 
        //    // // يعنى لازم تكتب حجم 
        //    // .HasColumnType("varchar(60)");

        //    // // Add Required 

        //    // modelBuilder.Entity<Employee>()
        //    //     .Property(N => N.Name)
        //    ////   .IsRequired(true); // => Not Allow Null 
        //    //     .IsRequired(false);// = // Allow Null


        //    //------------------------------------------------------------------

        //    // طريقه رقم 2
        //    modelBuilder.Entity<Employee>(E =>
        //    {
        //        E.HasKey(E => E.Id);

        //        E.Property(E => E.Name)
        //                 .HasColumnName("EmployeeName")
        //                 .HasColumnType("varchar(50)")
        //                 .HasMaxLength(50)
        //                 .IsRequired(false);

        //        E.Property(E => E.Salary)
        //                 .HasDefaultValue(8000);



        //    });







        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            #region Relation APIs

            #region One to One


            //modelBuilder.Entity<Employee>()
            //      .HasOne(E => E.ManagerDep)
            //      .WithOne(E => E.Manager)
            //      .HasForeignKey<Department>(D=> D.ManagerId)
            //      .OnDelete(DeleteBehavior.Restrict);
            #endregion

            #region One to Many RS

            // From Employee  

            modelBuilder.Entity<Employee>()
                .HasOne(E => E.EmployeeDepartment) // Each Employee Must Belong to Department
                .WithMany(D => D.Employees)
                .HasForeignKey(E => E.EmpDepId);

            //// From Department 
            ///
            //modelBuilder.Entity<Department>()
            //    .HasMany(D=> D.Employees)
            //    .WithOne(E=> E.EmployeeDepartment)
            //    .HasForeignKey(E => E.EmpDepId);



            #endregion

            #region Many to Many RS

            modelBuilder.Entity<Student>()
                .HasMany(C => C.Courses)
                .WithMany(S => S.Students)
                .UsingEntity<StdCrs>()
                .HasKey(SC => new { SC.StudentId, SC.CourseId }); // Composite Primar Key


            #endregion



            #endregion

            #region Seed Data Though Migration

            modelBuilder.Entity<Department>()
                .HasData
                (
                  new Department () {DepId = 10 , DepName = "Software"},
                  new Department () {DepId= 11, DepName = "MarKeting"}


                );

            #endregion
        }

        #endregion



        #endregion


        // If you must a Model Turned Into Table in DataBase
        // you must use DbSet<>
        // DbSet<> مساول عن تحويل ال Model الل Table
        public DbSet<Employee> Employees { get; set; }
        public DbSet<User> users { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }





    }
}
 