namespace StudentsTeacherManagementSystem.Dto
{
    public class StudentDto
    {
       
        public string? StudentName { get; set; }
        public IFormFile ImageUrl { get; set; }
        public int UDISENO { get; set; }

        public int SchoolId { get; set; }

    }
}
