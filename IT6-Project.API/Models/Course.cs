using System.Collections.Generic;

namespace IT6_Project.API.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        
        public int InstructorId { get; set; }
        public Instructor? Instructor { get; set; }
    }
}
