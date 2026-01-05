using StudentsTeacherManagementSystem.Models;

namespace StudentsTeacherManagementSystem.Repository.Definition
{
    public interface IStudent
    {
        public Task<Student> AddStudentAsync(Student student);
        public Task<List<Student>> GetAllStudentsAsync();
        public Task<bool> DeleteStudentAsync(int id);
        public Task<Student> UpdateStudentAsync(int id,Student student);
    }
}
