using System;
using System.Collections.Generic;

namespace IT6_Project.API.Models
{
    public class ClassSession
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
    }
}
