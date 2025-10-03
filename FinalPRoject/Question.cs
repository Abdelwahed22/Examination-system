using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FinalPRoject
{
    internal abstract class Question
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Marks { get; set; }
        public AnswerList Answers { get; set; }

        public Question(string header, string body, int marks)
        {
            Header = header;
            Body = body;
            Marks = marks;
            Answers = new AnswerList();
        }

        public override string ToString()
        {
            return $"{Header}: {Body} ({Marks} Marks)";
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }
            Question other = (Question)obj;
            return Body == other.Body && Marks == other.Marks;
        }

        public override int GetHashCode()
        {
            return (Body?.GetHashCode() ?? 0) * 17 + Marks.GetHashCode();
        }
    }
}