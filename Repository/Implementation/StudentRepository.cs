using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using StudentsTeacherManagementSystem.Data;
using StudentsTeacherManagementSystem.Helper;
using StudentsTeacherManagementSystem.Models;
using StudentsTeacherManagementSystem.Repository.Definition;

namespace StudentsTeacherManagementSystem.Repository.Implementation
{
    public class StudentRepository : IStudent
    {
        private readonly StudentsSchoolDbContext repo;
        public StudentRepository(StudentsSchoolDbContext repo)
        {
            this.repo = repo;
        }

        public async Task<Student> AddStudentAsync(Student s)
        {
            Student student = await this.repo.Students
                .FirstOrDefaultAsync(ob => ob.StudentName == s.StudentName);

            if (student != null)
            {
                return null; // student already exists
            }

            EntityEntry<Student> res = await this.repo.Students.AddAsync(s);
            await this.repo.SaveChangesAsync();

            return res.Entity;
        }

        public async Task<Student> UpdateStudentAsync(int id, Student student)
        {
            Student exist = await this.repo.Students.FirstOrDefaultAsync(ob => ob.StudentId == id);


            if (exist != null)
            {
                exist.StudentName = student.StudentName;
                
                exist.ImagePath = student.ImagePath;
                exist.UDISENO = student.UDISENO;
                exist.SchoolId = student.SchoolId;
                await this.repo.SaveChangesAsync();
                return exist;
            }
            return null;
        }

        public async Task<List<Student >> GetAllStudentsAsync()
        {
            return await this.repo.Students.Include(e => e.School).ToListAsync();
        }
        public async Task<Student?> GetStudentByIdAsync(int id)
        {
            Student s = await this.repo.Students.Include(e => e.School).FirstOrDefaultAsync(ob => ob.StudentId == id);
            return s;
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            Student? stu = await this.repo.Students.FirstOrDefaultAsync(ob => ob.StudentId == id);
            if (stu != null)
            {
                ImageHelper.DeleteImage(stu.ImagePath);
                this.repo.Students.Remove(stu);
                await this.repo.SaveChangesAsync();
                return true;
            }
            return false;
        }

    }
}
