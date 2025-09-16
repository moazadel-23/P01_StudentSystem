using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSystem.Data
{
    internal class StudentSystemContext : DbContext
    {
        public DbSet<Models.Student> Students { get; set; }
        public DbSet<Models.Course> Courses { get; set; }
        public DbSet<Models.Resource> Resources { get; set; }
        public DbSet<Models.HomeworkSubmission> Homeworks { get; set; }
        public DbSet<Models.StudentCourse> StudentsCourses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }

        override protected void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Models.Course>()
                .Property(e => e.Name)
                .HasMaxLength(80);
            
            modelBuilder.Entity<Models.Course>()
                .Property(e => e.Description)
                .IsUnicode(false)
                .IsRequired(true);

            modelBuilder.Entity<Models.Resource>()
                .Property(e => e.Name)
                .HasMaxLength(50);
            modelBuilder.Entity<Models.Resource>()
                .Property(e => e.Url)
                .IsUnicode(false);
        }

    }
}
