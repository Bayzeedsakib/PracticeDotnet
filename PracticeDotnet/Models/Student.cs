using System.ComponentModel.DataAnnotations;

namespace PracticeDotnet.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Name is required ")]
        [StringLength(50, MinimumLength = 3)]
        public string Name { get; set; }

        [Range(10,100, ErrorMessage = "Age must be between 10 to 100")]
        public int Age { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; }
    }
}
