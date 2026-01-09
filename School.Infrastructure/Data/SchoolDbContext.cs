using Microsoft.EntityFrameworkCore;
using School.Domain.Entities;
using School.Domain.Parent;
using School.Domain.Teacher;


namespace School.Infrastructure.Data
{
    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Parent> Parents { get; set; } = null!;
        public DbSet<Teacher> Teachers { set; get; } = null!;
        public DbSet<Class> Classes { get; set; } = null!;
        public DbSet<User> Users { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ✅ Teacher primary key
            modelBuilder.Entity<Teacher>()
                .HasKey(t => t.Id);

            // ✅ Class primary key
            modelBuilder.Entity<Class>()
                .HasKey(c => c.Id);

            // ✅ Relationship
            modelBuilder.Entity<Class>()
                .HasOne(c => c.Teacher)
                .WithMany(t => t.Classes)
                .HasForeignKey(c => c.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
