using System;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Api.Models
{
    public class Teacher
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        public int Age { get; set; }
        
        [Required]
        public string Specialization { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    }
}