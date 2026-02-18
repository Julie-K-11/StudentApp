using WebApplitacion1.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace StudentApp.DAL
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Products { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}
