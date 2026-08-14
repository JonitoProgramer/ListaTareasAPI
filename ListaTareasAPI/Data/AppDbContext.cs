using ListaTareasAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ListaTareasAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }

    }
}
