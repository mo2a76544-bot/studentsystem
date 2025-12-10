using Microsoft.EntityFrameworkCore;
using studentsystem.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace studentsystem.Data
{
    internal class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Course> Courses { get; set; }

        public virtual DbSet<Student> Students { get; set; }

        public virtual DbSet<HomeworkSubmission> HomeworkSubmissions { get; set; }

        public virtual DbSet<Resourse> Resources { get; set; }
        public virtual DbSet<StudentCourse> StudentCourses { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            
                optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=StudentSystem;Connect Timeout=30;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;");
            
        }
        protected override void OnModelCreating(ModelBuilder model)
        {
            model.Entity<Student>(e =>
            {
                e.Property(s => s.Name).HasMaxLength(100).IsUnicode();
                e.Property(s => s.PhoneNumber).HasMaxLength(10).IsUnicode(false);

                e.HasMany(s => s.CourseEnrollments)
                 .WithOne(sc => sc.Student)
                 .HasForeignKey(sc => sc.StudentId);
            });

            model.Entity<Course>(e =>
            {
                e.Property(c => c.Name).HasMaxLength(80).IsUnicode();
                e.Property(c => c.Description).IsUnicode();

                e.HasMany(c => c.Resources)
                 .WithOne(r => r.Course)
                 .HasForeignKey(r => r.CourseId);

                e.HasMany(c => c.HomeworkSubmissions)
                 .WithOne(h => h.Course)
                 .HasForeignKey(h => h.CourseId);
            });

            model.Entity<Resourse>(e =>
            {
                e.Property(r => r.Name).HasMaxLength(50).IsUnicode();
                e.Property(r => r.Url).IsUnicode(false);
            });

            model.Entity<HomeworkSubmission>(e =>
            {
                e.Property(h => h.Content).IsUnicode(false);
            });

            model.Entity<StudentCourse>()
                 .HasKey(sc => new { sc.StudentId, sc.CourseId });
        }
    }
}
