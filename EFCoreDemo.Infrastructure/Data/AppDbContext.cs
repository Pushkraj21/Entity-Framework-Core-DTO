using EFCoreDemo.Domian.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFCoreDemo.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :  base(options) { }

        public DbSet<Employee>Employees { get; set; }
        public DbSet<Department>Departments { get; set; }
    }
}
