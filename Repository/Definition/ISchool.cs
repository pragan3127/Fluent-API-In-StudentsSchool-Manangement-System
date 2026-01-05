using StudentsTeacherManagementSystem.Models;

namespace StudentsTeacherManagementSystem.Repository.Definition
{
    public interface ISchool
    {
        Task<School> AddSchoolAsync(School school);
        Task<List<School>> GetAllSchoolsAsync();

        Task<School> GetSchoolByIdAsync(int id);
        Task<bool> DeleteSchoolAsync(int id);
        Task<School> UpdateSchoolAsync(int id, School school);
    }
}
