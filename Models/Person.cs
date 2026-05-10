using System.ComponentModel.DataAnnotations;

namespace MegaTec_Task.Models
{
    public class Person
    {
        public int Id { get; set; }
        
        // פיצול שם (חלק ב' - דרישה 23)
        [Required]
        public string FirstName { get; set; } = string.Empty;
        [Required]
        public string LastName { get; set; } = string.Empty;

        public string? Phone { get; set; }
        public string Email { get; set; } = string.Empty;
        public string? ImagePath { get; set; }

        // שדה סטטוס (חלק ב' - דרישה 24)
        public bool IsActive { get; set; } = true;
    }
}