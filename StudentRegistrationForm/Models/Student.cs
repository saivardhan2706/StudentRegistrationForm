using System.ComponentModel.DataAnnotations;

namespace StudentRegistrationForm.Models
{
    public class Student
    {
       
        public int Id { get; set; }

        [Required(ErrorMessage ="Name is Required")]
        public string Name { get; set; }

        [Required]
        [EmailAddress(ErrorMessage ="Invalid Email")]
        public string Email { get; set; }

        [Required]
        [Range(21,60 ,ErrorMessage = "Age must be between 21 and 60")]
        public int Age { get; set; }
        [Required(ErrorMessage ="Please select a Course")]
        public string Course { get; set; }
    }
}
