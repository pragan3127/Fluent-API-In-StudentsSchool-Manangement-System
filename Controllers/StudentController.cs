using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentsTeacherManagementSystem.Dto;
using StudentsTeacherManagementSystem.Helper;
using StudentsTeacherManagementSystem.Models;
using StudentsTeacherManagementSystem.Repository.Definition;
using StudentsTeacherManagementSystem.Repository.Implementation;

namespace StudentsTeacherManagementSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentRepository repo;
        public StudentController(StudentRepository repo)
        {
            this.repo = repo;
        }

        [HttpPost("Add")]
        public async  Task<IActionResult> AddStudent([FromForm] StudentDto dto)
        {
            string name =ImageHelper.SaveImage(dto.ImageUrl);
            Student stu = new Student()
            {
                StudentName = dto.StudentName,
               UDISENO= dto.UDISENO,
                SchoolId = dto.SchoolId,
                ImagePath = name
            };

            var res =await this.repo.AddStudentAsync(stu);
            if(res != null)
            {
                return Ok(ApiResponse<Student>.Success("Student Successfully Added..", res));
            }
            return BadRequest(ApiResponse<string>.Failure("Failed to Added Student"));
        }

        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateStudentAsync(int id, [FromForm] StudentDto dto)
        {
            string name = ImageHelper.SaveImage(dto.ImageUrl);
            Student emp = new Student()
            {
                StudentName= dto.StudentName,
                UDISENO=dto.UDISENO,
               SchoolId = dto.SchoolId,
                ImagePath = name
            };
            var res = await this.repo.UpdateStudentAsync(id, emp);
            if (res != null)
            {
                return Ok(ApiResponse<Student>.Success("Student Successfully Updated..",res));
            }
            return NotFound(ApiResponse<string>.Failure("Student not found"));
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllStudents()
        {
            var res = await this.repo.GetAllStudentsAsync();
            return Ok(res);
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var res = await this.repo.GetStudentByIdAsync(id);
            if (res != null)
            {
                return Ok(ApiResponse<Student>.Success("Student Fetched By Id Successfully",res));
            }
            return NotFound(ApiResponse<string>.Failure("Student not found"));
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var res = await this.repo.DeleteStudentAsync(id);
            if (res)
            {
                return Ok(ApiResponse<int>.Success("Student deleted successfully",id));
            }
            return NotFound(ApiResponse<string>.Failure("Student not found"));
        }
    }
}

