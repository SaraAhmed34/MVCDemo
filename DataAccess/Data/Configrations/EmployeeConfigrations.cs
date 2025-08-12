using Demo.DataAccess.Models;
using Demo.DataAccess.Models.EmployeeModel;
using Demo.DataAccess.Models.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DataAccess.Data.Configrations
{
    public class EmployeeConfigrations : BaseEntityConfigrations<Employee>, IEntityTypeConfiguration<Employee>
    {
        public new void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(E => E.Name).HasColumnType("varchar(50)");
            builder.Property(E => E.Address).HasColumnType("varchar(150)");
            builder.Property(E => E.Salary).HasColumnType("decimal(10,2)");
            builder.Property(E => E.Gender)
                .HasConversion((EmpGender)=>EmpGender.ToString(),
                              (_gender)=>(Gender)Enum.Parse(typeof(Gender), _gender));
            builder.Property(E => E.EmployeeType)
                .HasConversion((EmployeeType) => EmployeeType.ToString(),
                              (Employee) => (EmployeeType)Enum.Parse(typeof(EmployeeType), Employee));
            base.Configure(builder);

        }
    }
}
