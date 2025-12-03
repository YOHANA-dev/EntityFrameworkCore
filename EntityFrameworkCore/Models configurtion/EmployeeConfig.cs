using EntityFrameworkCore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFrameworkCore.Models_configurtion
{
    // Flouent APIs Inside Class
    // you must Implement Built-in Interface IEntityTypeConfigurtion<>
    internal class EmployeeConfig : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            // Assign Fluent APIs
            
            builder.HasKey( E =>E .Id);
            builder.Property( E => E .Id )
                   .UseIdentityColumn(1,1);

            builder.Property(E => E.Name)
                   .HasColumnName("EmployeeName")
                   .HasColumnType("varchar(60)")
                   .HasMaxLength(100)
                   .IsRequired(false); 




        }
    }
}

