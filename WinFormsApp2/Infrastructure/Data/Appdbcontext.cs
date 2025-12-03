using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Domain;

namespace WinFormsApp2.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Tarea> Tareas { get; set; }
    }
}
