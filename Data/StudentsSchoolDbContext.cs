using Microsoft.EntityFrameworkCore;
using StudentsTeacherManagementSystem.Models;

namespace StudentsTeacherManagementSystem.Data
{
    public class StudentsSchoolDbContext: DbContext
    {
        public StudentsSchoolDbContext(DbContextOptions<StudentsSchoolDbContext> options):base(options)
        {
            
        }

      public  DbSet<School> School { get; set; }
       public DbSet<Student> Students { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<School>()
                .HasMany(t => t.Students)
                .WithOne(s => s.School)
                .HasForeignKey(s => s.SchoolId);
        }
    }
}
