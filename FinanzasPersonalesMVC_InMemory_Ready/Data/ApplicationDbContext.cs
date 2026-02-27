using FinanzasPersonalesMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanzasPersonalesMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Gasto> Gastos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Gasto>(b =>
            {
                b.Property(p => p.Descripcion).IsRequired().HasMaxLength(250);
                b.Property(p => p.Monto).HasColumnType("decimal(18,2)");
            });
        }
    }
}
