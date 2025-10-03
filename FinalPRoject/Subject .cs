using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace FinalPRoject
{
    internal class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }

        // New property to hold enrolled students
        public List<Student> EnrolledStudents { get; set; } = new List<Student>();
    }
}