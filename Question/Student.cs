using System;
using System.Collections.Generic;
using System.Text;

namespace Question
{
    public class Student
    {
        public string StudentName { get; set; }

        public Student(string name)
        {
            StudentName = name;
        }
        public void OnExamStarted(string message)
        {
            Console.WriteLine($"[Notification for {StudentName}]: {message}");
        }
    }
}
