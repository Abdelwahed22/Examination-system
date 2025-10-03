using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace FinalPRoject
{
    internal enum ExamMode
    {
        Starting,
        Queued,
        Finished,
    }

    // 1. Define the delegate (the signature for our event handler)
    internal delegate void ExamStartingEventHandler(Exam exam);

    internal abstract class Exam
    {
        // 2. Define the event
        public event ExamStartingEventHandler ExamStarted;

        // 3. Store the mode in a private field
        private ExamMode _mode;

        // 4. Change Mode to a full property to control when the event fires
        public ExamMode Mode
        {
            get { return _mode; }
            set
            {
                _mode = value;
                // If the new mode is "Starting", fire the event
                if (_mode == ExamMode.Starting)
                {
                    OnExamStarted();
                }
            }
        }

        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Subject ExamSubject { get; set; }
        public Dictionary<Question, AnswerList> QuestionAnswerDict { get; set; }

        // 5. A helper method to safely fire the event
        protected virtual void OnExamStarted()
        {
            ExamStarted?.Invoke(this);
        }

        public abstract void ShowExam();
    }
}