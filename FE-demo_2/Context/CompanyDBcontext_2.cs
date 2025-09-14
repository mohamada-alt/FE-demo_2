using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using EF_Demo2.Models;
using EF_Demo2.Models_Configration;
using Microsoft.EntityFrameworkCore;

namespace EF_Demo2.Context
{
    public class CompanyDBcontext_2: DbContext
    {

        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.; database=CompanyEFdemo2; trusted_connection=true; TrustServerCertificate=true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            modelBuilder.Entity<User>()
                .HasOne(x => x.UserProfile)
                .WithOne(x => x.User)
                .HasForeignKey<UserProfile>(x => x.UserID);
            modelBuilder.Entity<Category>()
                .HasMany(x => x.Products)
                .WithOne(x => x.Category)
                .HasForeignKey(x => x.CategoryId);

            base.OnModelCreating(modelBuilder);


        }

        public DbSet<Models.Employee> Employees { get; set; }
        public DbSet<Models.Department> Departments { get; set; }

        public DbSet<Models.User> Users { get; set; }

        public DbSet<Models.UserProfile> UserProfiles { get; set; }

        public DbSet<Models.Category> Categories{ get; set; }

        public DbSet<Models.product> products{ get; set; }


    }
}
