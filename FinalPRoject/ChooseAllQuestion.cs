using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace FinalPRoject
{
    internal class ChooseAllQuestion : Question
    {
        public List<int> CorrectAnswerIds { get; set; }

        public ChooseAllQuestion(string header, string body, int marks, List<int> correctAnswerIds)
            : base(header, body, marks)
        {
            this.CorrectAnswerIds = correctAnswerIds;
        }
    }
}