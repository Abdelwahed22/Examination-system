using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FinalPRoject
{
    internal class FinalExam : Exam
    {
        public override void ShowExam()
        {
            int totalMarks = 0;
            int studentScore = 0;

            // Loop through each question in the exam
            foreach (Question q in QuestionAnswerDict.Keys)
            {
                // 1. Display the question and its choices
                Console.WriteLine(q);
                foreach (Answer ans in q.Answers)
                {
                    Console.WriteLine(ans);
                }

                // 2. Get the user's answer(s)
                Console.Write("\nEnter your answer ID (for multiple answers, separate with commas): ");
                string userInput = Console.ReadLine();
                AnswerList studentAnswers = new AnswerList();
                string[] userAnswerIds = userInput.Split(',');

                foreach (string idStr in userAnswerIds)
                {
                    if (int.TryParse(idStr.Trim(), out int chosenId))
                    {
                        Answer chosenAnswer = q.Answers.FirstOrDefault(a => a.AnswerId == chosenId);
                        if (chosenAnswer != null)
                        {
                            studentAnswers.Add(chosenAnswer);
                        }
                    }
                }

                // Store the student's answers in the dictionary
                QuestionAnswerDict[q] = studentAnswers;
                totalMarks += q.Marks;
                Console.WriteLine("\n====================\n");
            }

            // 3. Grade the exam and show the score ONLY
            Console.WriteLine("Exam Finished. Calculating your score.");

            foreach (Question q in QuestionAnswerDict.Keys)
            {
                AnswerList userAnswers = QuestionAnswerDict[q];
                bool isCorrect = false;

                // Check correctness based on question type
                if (q is TrueOrFalseQuestion tfq)
                {
                    int userAnswerId = userAnswers.FirstOrDefault()?.AnswerId ?? -1;
                    isCorrect = (tfq.CorrectAnswer && userAnswerId == 1) || (!tfq.CorrectAnswer && userAnswerId == 2);
                }
                else if (q is ChooseOneQuestion coq)
                {
                    int userAnswerId = userAnswers.FirstOrDefault()?.AnswerId ?? -1;
                    isCorrect = coq.CorrectAnswerId == userAnswerId;
                }
                else if (q is ChooseAllQuestion caq)
                {
                    var userAnsIds = userAnswers.Select(a => a.AnswerId).OrderBy(id => id).ToList();
                    var correctAnsIds = caq.CorrectAnswerIds.OrderBy(id => id).ToList();
                    isCorrect = userAnsIds.SequenceEqual(correctAnsIds);
                }

                if (isCorrect)
                {
                    studentScore += q.Marks;
                }
            }

            Console.WriteLine($"\nYour final score is: {studentScore} out of {totalMarks}");
        }
    }
}