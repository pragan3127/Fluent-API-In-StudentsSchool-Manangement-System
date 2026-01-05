using Microsoft.AspNetCore.Mvc;
using StudentsTeacherManagementSystem.Dto;
using StudentsTeacherManagementSystem.Helper;
using StudentsTeacherManagementSystem.Models;
using StudentsTeacherManagementSystem.Repository.Definition;
using StudentsTeacherManagementSystem.Repository.Implementation;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace StudentsTeacherManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly ISchool repo;
        public SchoolController(ISchool repo)
        {
            this.repo = repo;
        }

        [HttpPost("Add")]
        public async Task<IActionResult> AddSchool([FromBody] SchoolDto School)
        {
            School school = new School()
            {
                SchoolName = School.SchoolName,
               UDISENO = School.UDISENO
               
            };
            School res = await repo.AddSchoolAsync(school);
            if (res != null)
            {
                return Ok(ApiResponse<School>.Success("School Successfully Added.", res));

            }
            return BadRequest(ApiResponse<string>.Failure("Failed to Add  School"));

        }
        [HttpGet("GetAllSchools")]
        public async Task<IActionResult> GetAllSchools()
        {
            IEnumerable<School> school = await repo.GetAllSchoolsAsync();

            if (school != null && school.Count() > 0)
            {
                return Ok(ApiResponse<IEnumerable<School>>.Success("All School Successfully Fetched...", school));
            }
            return NotFound(ApiResponse<string>.Failure("Unable to Fetch All School..."));
        }

        [HttpGet("GetCategoryById/{id}")]
        public async Task<IActionResult> GetSchoolById(int id)
        {
            var res = await this.repo.GetSchoolByIdAsync(id);
            if (res != null)
            {
                return Ok(ApiResponse<School>.Success("School Fetched By Id Successfully..", res));
            }
            return NotFound(ApiResponse<string>.Failure("Unable to fetch School By Id "));

        }


        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteSchool(int id)
        {
            bool isDeleted = await this.repo.DeleteSchoolAsync(id);

            return isDeleted ? Ok(ApiResponse<int>.Success("School Deleted Successfully.", id))
                : BadRequest(ApiResponse<string>.Failure("School Failed to Deleted"));
        }


        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateSchool(int id, SchoolDto school)
        {
            School update = new School()
            {
                SchoolName = school.SchoolName,
                UDISENO = school.UDISENO,
                
            };
            var res = await this.repo.UpdateSchoolAsync(id, update);
            return res != null ? Ok(ApiResponse<School>.Success("School Successfully Updated..", res)) :
               NotFound("School Not Updated..");
        }
    }
}
