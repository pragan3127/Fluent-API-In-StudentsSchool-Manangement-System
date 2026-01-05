using System.ComponentModel.DataAnnotations;

namespace StudentsTeacherManagementSystem.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string? StudentName { get; set; }
        
        public string ImagePath { get; set; }

        public int UDISENO { get; set; }

       public School? School { get; set; }
        public int SchoolId { get; set; }

    }
}
