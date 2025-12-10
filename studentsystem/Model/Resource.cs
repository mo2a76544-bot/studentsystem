using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace studentsystem.Model
{
    public class Resourse
    {
        public int ResourceId { get; set; }

        public string Name { get; set; }

        public string Url { get; set; }

        public ResourceType ResourceType { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }
    }
}
