using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Api.Models
{
    public class CreateTeacherRequest
    {
        [Required]
        public string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public int Age { get; set; }
        
        [Required]
        public string Specialization { get; set; }
    }

    public class UpdateTeacherRequest
    {
        [Required]
        public string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public int Age { get; set; }
        
        [Required]
        public string Specialization { get; set; }
    }
}