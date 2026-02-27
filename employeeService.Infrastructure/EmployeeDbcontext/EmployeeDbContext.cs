using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using employeeService.Core.Entities;
using System.Runtime.CompilerServices;

namespace employeeService.Infrastructure.EmployeeDbcontext
{
    public class EmployeeDbContext : DbContext
    {
        private readonly IConfiguration _configuration;
        private readonly IDbConnection _connection;
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {


        }
        public DbSet<Employee> Employees { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.EmployeeId);
                entity.Property(e => e.EmployeeName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.EmployeeAge).IsRequired();
                entity.Property(e => e.EmployeeSalary).IsRequired().HasColumnType("decimal(18,2)");

                entity.ToTable("Employees");
            });

        }
    }
}
