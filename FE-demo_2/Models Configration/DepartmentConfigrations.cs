using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using EF_Demo2.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Demo2.Models_Configration
{
    public class DepartmentConfigrations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(x => x.DeptId);
            builder.Property(x => x.DeptId)
                        .UseIdentityColumn(10, 10);
            builder.Property(x => x.Name)
                        .HasMaxLength(20)
                        .HasColumnType("varchar")
                        .HasMaxLength(20)
                        .HasColumnName("Department Name")
                        .HasDefaultValue("IT")
                        .IsRequired(false);
            builder.Property(x => x.dateofcreation)
                        .HasColumnType("date")
                        .HasDefaultValueSql("GETDATE()");
                        //.HasDefaultValue(DateTime.Now); 
                        
        }
    }
}
