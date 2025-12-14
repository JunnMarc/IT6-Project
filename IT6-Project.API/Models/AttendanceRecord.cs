using System;

namespace IT6_Project.API.Models
{
    public class AttendanceRecord
    {
        public int Id { get; set; }
        public int ClassSessionId { get; set; }
        public ClassSession? ClassSession { get; set; }
        
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        
        public string Status { get; set; } = "Absent"; // Present, Absent, Late, Excused
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
