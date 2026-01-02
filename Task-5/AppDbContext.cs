using Microsoft.EntityFrameworkCore;
using Task_5.Entity;

namespace Task_5
{
    public class AppDbContext  :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Enable Lazy Loading Proxies here
            optionsBuilder.UseLazyLoadingProxies();
        }
    }
}
