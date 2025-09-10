using Microsoft.EntityFrameworkCore;
using TaskManager.CrossCutting.Models;

namespace TaskManager.CrossCutting.Data
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TaskItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CreationDate).IsRequired();
                entity.Property(e => e.DueDate).IsRequired();
                entity.Property(e => e.IsCompleted).IsRequired();
            });
        }
    }
}
