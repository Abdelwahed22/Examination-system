using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FinalPRoject
{
    internal class TrueOrFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public TrueOrFalseQuestion(string header, string body, int marks, bool correctAnswer)
            : base(header, body, marks)
        {
            this.CorrectAnswer = correctAnswer;
        }
    }
}