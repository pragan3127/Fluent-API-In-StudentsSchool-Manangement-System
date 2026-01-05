using Microsoft.EntityFrameworkCore;
using StudentsTeacherManagementSystem.Data;
using StudentsTeacherManagementSystem.Models;
using StudentsTeacherManagementSystem.Repository.Definition;

namespace StudentsTeacherManagementSystem.Repository.Implementation
{
    public class SchoolRepository:ISchool
    {

        private readonly StudentsSchoolDbContext repo;

        public SchoolRepository(StudentsSchoolDbContext repo)
        {
            this.repo = repo;
        }

       public async Task<School> AddSchoolAsync(School school)
        {
            var exist = await this.repo.School
        .FirstOrDefaultAsync(t => t.SchoolName == school.SchoolName);

            if (exist != null)
            {
                return null; // duplicate found
            }

            var result = await this.repo.School.AddAsync(school);
            await this.repo.SaveChangesAsync();
            return result.Entity;

        }

        public async Task<bool> DeleteSchoolAsync(int id)
        {
            var exist = await this.repo.School.FirstOrDefaultAsync(t => t.SchoolId == id);
            if (exist != null)
            {
                this.repo.School.Remove(exist);
                await this.repo.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task <List<School>> GetAllSchoolsAsync()
        {
            return await this.repo.School.ToListAsync();
        }

      public  async Task<School?>GetSchoolByIdAsync(int id)
        {
           return await this.repo.School.FirstOrDefaultAsync(ob=>ob.SchoolId==id);
        }

      public  async Task<School>UpdateSchoolAsync(int id, School school)
        {
            var exist = await this.repo.School.FirstOrDefaultAsync(ob=> ob.SchoolId == id);
            if (exist != null) 
            {
                exist.SchoolName = school.SchoolName;
                exist.UDISENO = school.UDISENO;
                
                this.repo.School.Update(exist);
                await this.repo.SaveChangesAsync();
                return exist;
            }
            return null;
        }
    }
}
