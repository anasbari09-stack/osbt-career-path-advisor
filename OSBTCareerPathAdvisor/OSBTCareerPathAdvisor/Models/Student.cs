using System;

namespace OSBTCareerPathAdvisor.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string StudyLevel { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
