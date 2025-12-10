using System;
using System.Collections.Generic;
using System.Text;

namespace studentsystem.Model
{
    public class Course
    {
        public int CourseId { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public decimal Price { get; set; }

        public ICollection<Resourse> Resources { get; set; }
            = new HashSet<Resourse>();

        public ICollection<StudentCourse> StudentsEnrolled { get; set; }
            = new HashSet<StudentCourse>();

        public ICollection<HomeworkSubmission> HomeworkSubmissions { get; set; }
            = new HashSet<HomeworkSubmission>();
    }
}
