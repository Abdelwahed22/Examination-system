using System;

namespace FinalPRoject
{
    internal class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }

        // This is the method that will run when the student gets a notification
        public void ExamNotification(Exam exam)
        {
            Console.WriteLine($"--- NOTIFICATION for {StudentName} ---");
            Console.WriteLine($"The exam for {exam.ExamSubject.SubjectName} is now starting!");
            Console.WriteLine($"------------------------------------");
        }
    }
}