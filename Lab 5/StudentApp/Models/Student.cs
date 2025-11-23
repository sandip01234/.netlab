using System.ComponentModel.DataAnnotations;

namespace StudentApp.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "Course is required")]
        public string Course { get; set; } = "";

        [Required(ErrorMessage = "Semester is required")]
        [Range(1, 12, ErrorMessage = "Semester must be between 1 and 12")]
        public int Semester { get; set; }
    }
}
