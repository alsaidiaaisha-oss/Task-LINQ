using Microsoft.EntityFrameworkCore;
using Task_LINQ.Models;

namespace Task_LINQ.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        public DbSet<Department> Departments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=(localdb)\\MSSQLLocalDB;Database=TaskLINQDB;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}