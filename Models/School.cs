using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace StudentsTeacherManagementSystem.Models
{
    public class School
    {
        [Key]
        public int SchoolId { get; set; }
        public string? SchoolName { get; set; }
        public int UDISENO { get; set; }


        [JsonIgnore]

        public List<Student> Students { get; set; } = new List<Student>();
    }
}
