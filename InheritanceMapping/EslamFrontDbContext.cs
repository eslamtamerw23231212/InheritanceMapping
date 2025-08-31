using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InheritanceMapping
{
    internal class EslamFrontDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-IAKU8TK;Database=BackEnd01Db;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder) //TABLE PER HERICHARY AS ONE TABLE
        {
            //modelBuilder.Entity<FullTimeEmployee>()
            //    .HasBaseType<Employee>();                           //Table Per Herichary
            //modelBuilder.Entity<PartTimeEmployee>()
            //    .HasBaseType<Employee>();
            //modelBuilder.Entity<Employee>()
            //    .HasDiscriminator<string>("EmployeeName") //مميز
            //    .HasValue<FullTimeEmployee>("FTE")
            //    .HasValue<PartTimeEmployee>("PTE");
            modelBuilder.Entity<FullTimeEmployee>().ToTable("PartTimeEmployee");
            modelBuilder.Entity<PartTimeEmployee>().ToTable("FullTimeEmployee");
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<PartTimeEmployee> partTimeEmployees { get; set; }
        public DbSet<FullTimeEmployee> fullTimeEmployees { get; set; }
    }
}
