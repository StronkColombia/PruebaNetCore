// TaskAdo/ApplicationDbContext.cs

using Microsoft.EntityFrameworkCore;
using TaskEntidades; // Asume que TaskItem y User están aquí

namespace TaskDATA
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        { 
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Email = "pruebaapi@mail.com", PasswordHash = "StronkPrueba" }
            );
             
            modelBuilder.Entity<TaskItem>()
                .HasOne(t => t.User)
                .WithMany(u => u.Tasks)
                .HasForeignKey(t => t.UserId);

            base.OnModelCreating(modelBuilder);
        }
    }
}