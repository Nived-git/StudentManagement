using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Api.Models
{
    public class CreateStudentRequest
    {
        [Required]
        public string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public int Age { get; set; }
        
        [Required]
        public string Course { get; set; }
    }

    public class UpdateStudentRequest
    {
        [Required]
        public string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public int Age { get; set; }
        
        [Required]
        public string Course { get; set; }
    }
}
