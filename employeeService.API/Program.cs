using employeeService.Core.RepositoryContracts;
using employeeService.Core.ServiceContracts;
using employeeService.Core.Services;
using System;
using employeeService.Infrastructure.EmployeeDbcontext;
using Microsoft.EntityFrameworkCore;
using employeeService.Infrastructure.EmployeeRepository;
using employeeService.Core.Mapping;
using Microsoft.Extensions.DependencyInjection;
namespace employeeService.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddControllers();
            builder.Services.AddScoped<IEmployeeService,EmployeeService>();
            builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
            builder.Services.AddDbContext<EmployeeDbContext>(options =>
            options.UseSqlServer(
          builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile(new EmployeeMappingProfile());
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
