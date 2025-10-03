using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalPRoject
{
    internal class ChooseOneQuestion : Question
    {
        public int CorrectAnswerId { get; set; }

        public ChooseOneQuestion(string header, string body, int marks, int correctAnswerId)
            : base(header, body, marks)
        {
            this.CorrectAnswerId = correctAnswerId;
        }
    }
}
