using ChatbotWebApi.Model;
using Microsoft.EntityFrameworkCore;

namespace ChatbotWebApi.DataManager
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }
        public DbSet<Persona> Personas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Persona>().Property(p => p.PromptTemplate).HasColumnType("nvarchar(max)");
            modelBuilder.Entity<Persona>().Property(p => p.AvatarUrl).HasMaxLength(500);
        }
    }
}
