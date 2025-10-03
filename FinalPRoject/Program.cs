using System;
using System.Collections.Generic;

namespace FinalPRoject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Create Students
            Student student1 = new Student() { StudentId = 101, StudentName = "Ahmed" };
            Student student2 = new Student() { StudentId = 102, StudentName = "Sara" };

            // 2. Create a Subject and enroll students
            Subject cSharpSubject = new Subject() { SubjectId = 1, SubjectName = "C# Basics" };
            cSharpSubject.EnrolledStudents.Add(student1);
            cSharpSubject.EnrolledStudents.Add(student2);

            // 3. Create Questions (same as before)
            QuestionList questions = new QuestionList();
            questions.LogFilePath = @"D:\ITI Training\Advanced C#\LABS\lab8\FinalPRoject\FinalPRoject\log.txt"; 

            TrueOrFalseQuestion q1 = new TrueOrFalseQuestion("Question 1", "Is C# a statically typed language?", 5, true);
            q1.Answers.Add(new Answer() { AnswerId = 1, AnswerText = "True" });
            q1.Answers.Add(new Answer() { AnswerId = 2, AnswerText = "False" });
            questions.Add(q1);

            ChooseOneQuestion q2 = new ChooseOneQuestion("Question 2", "Which keyword is used to inherit from a class?", 10, 1);
            q2.Answers.Add(new Answer() { AnswerId = 1, AnswerText = ":" });
            q2.Answers.Add(new Answer() { AnswerId = 2, AnswerText = "inherits" });
            q2.Answers.Add(new Answer() { AnswerId = 3, AnswerText = "extends" });
            questions.Add(q2);

            ChooseAllQuestion q3 = new ChooseAllQuestion("Question 3", "Which of the following are value types in C#?", 10, new List<int> { 1, 3 });
            q3.Answers.Add(new Answer() { AnswerId = 1, AnswerText = "int" });
            q3.Answers.Add(new Answer() { AnswerId = 2, AnswerText = "string" });
            q3.Answers.Add(new Answer() { AnswerId = 3, AnswerText = "bool" });
            q3.Answers.Add(new Answer() { AnswerId = 4, AnswerText = "object" });
            questions.Add(q3);

            // 4. Create both types of exams
            PracticeExam practiceExam = new PracticeExam();
            FinalExam finalExam = new FinalExam();

            Exam[] exams = { practiceExam, finalExam };
            foreach (var exam in exams)
            {
                exam.ExamSubject = cSharpSubject;
                exam.Time = 60;
                exam.QuestionAnswerDict = new Dictionary<Question, AnswerList>();
                foreach (Question q in questions)
                {
                    exam.QuestionAnswerDict.Add(q, new AnswerList());
                }
                exam.NumberOfQuestions = exam.QuestionAnswerDict.Count;
            }

            // 5. Subscribe students to the events
            foreach (Student student in cSharpSubject.EnrolledStudents)
            {
                practiceExam.ExamStarted += student.ExamNotification;
                finalExam.ExamStarted += student.ExamNotification;
            }

            // 6. Ask the user to choose the exam type
            Console.WriteLine("Which type of exam would you like to take?");
            Console.WriteLine("1. Practice Exam");
            Console.WriteLine("2. Final Exam");
            Console.Write("Enter your choice (1 or 2): ");

            string choice = Console.ReadLine();
            Exam selectedExam = null;

            if (choice == "1")
            {
                selectedExam = practiceExam;
            }
            else if (choice == "2")
            {
                selectedExam = finalExam;
            }

            if (selectedExam != null)
            {
                // 7. Set the mode to Starting to trigger notifications
                selectedExam.Mode = ExamMode.Starting;

                // 8. Show the exam
                selectedExam.ShowExam();
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }

            Console.WriteLine("\nProgram Finished. Press any key to exit.");
            Console.ReadKey();
        }
    }
}