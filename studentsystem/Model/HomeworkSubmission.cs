using System;
using System.Collections.Generic;
using System.Net.Mime;
using System.Text;

namespace studentsystem.Model
{
    public class HomeworkSubmission
    {
        public int HomeworkId { get; set; }

        public string Content { get; set; } 

        public ContentType ContentType { get; set; }

        public DateTime SubmissionTime { get; set; }

        public int StudentId { get; set; }
        public Student Student { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}
