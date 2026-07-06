namespace Question
{
    class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject(101, "C# Course");
            string questionsFilePath = "ExamQuestions.txt";
            string practiceLogPath = "practice_exam_log.txt";
            string finalLogPath = "final_exam_log.txt";

            Console.WriteLine("Examination Management System ");
            Console.WriteLine("\nWho is this?\n \n1- Instructor (Add/Manage Questions)\n2- Student (Take the Exam)");
            Console.Write("Your choice: ");
            string userRole = Console.ReadLine();

            if (userRole == "1")
            {
                Console.WriteLine("\n--- Instructor Dashboard ---");
                bool addingQuestions = true;
                int questionCounter = 1;

                while (addingQuestions)
                {
                    Console.WriteLine($"\n--- Adding Question {questionCounter} ---");
                    Console.WriteLine("Select Question Type: \n1- True or False (TF)\n2- Choose One (MC1)\n3- Choose Multiple (MCA)");
                    Console.Write("Choice: ");
                    string qType = Console.ReadLine();

                    Console.Write("Enter Question Header: "); string header = Console.ReadLine();
                    Console.Write("Enter Question Body: "); string body = Console.ReadLine();
                    Console.Write("Enter Question Marks: "); int marks = int.Parse(Console.ReadLine());
                    string entry = "";

                    if (qType == "1")
                    {
                        Console.Write("Enter correct answer (True/False): ");
                        string correctAnswer = Console.ReadLine();
                        entry = $"TF*{header}*{body}*{marks}*{correctAnswer}";
                    }
                    else if (qType == "2")
                    {
                        Console.Write("Option 1: "); string op1 = Console.ReadLine();
                        Console.Write("Option 2: "); string op2 = Console.ReadLine();
                        Console.Write("Option 3: "); string op3 = Console.ReadLine();
                        Console.Write("Enter the EXACT correct answer: "); string correctAns = Console.ReadLine();
                        entry = $"MC1*{header}*{body}*{marks}*{op1}*{op2}*{op3}*{correctAns}";
                    }
                    else if (qType == "3")
                    {
                        Console.Write("Option 1: "); string op1 = Console.ReadLine();
                        Console.Write("Option 2: "); string op2 = Console.ReadLine();
                        Console.Write("Option 3: "); string op3 = Console.ReadLine();
                        Console.Write("Option 4: "); string op4 = Console.ReadLine();
                        Console.Write("Enter ALL correct answers (comma separated, e.g., Blue,Red): ");
                        string correctAnswers = Console.ReadLine();
                        entry = $"MCA*{header}*{body}*{marks}*{op1}*{op2}*{op3}*{op4}*{correctAnswers}";
                    }
                    using (System.IO.StreamWriter sw = new System.IO.StreamWriter(questionsFilePath, append: true))
                    {
                        sw.WriteLine(entry);
                    }
                    Console.Write("Add another question? (y/n): ");
                    if (Console.ReadLine().ToLower() != "y") addingQuestions = false;
                    questionCounter++;
                }
                Console.WriteLine("\nQuestions saved successfully! Please restart the program as a Student to take the exam.");
            }

            else if (userRole == "2")
            {
                Console.WriteLine("\n--- Student Dashboard ---");
                Console.Write("Enter your name: ");
                string name = Console.ReadLine();
                Student currentStudent = new Student(name);
                Console.WriteLine("Choose Exam Type: \n1- Practice Exam\n2- Final Exam");
                Console.Write("Your choice: ");
                string examChoice = Console.ReadLine();

                Exam userExam = null;
                if (examChoice == "1")
                    userExam = new PracticeExam(30, 0, subject, practiceLogPath);
                else if (examChoice == "2")
                    userExam = new FinalExam(60, 0, subject, finalLogPath);
                else
                {
                    Console.WriteLine("Invalid choice. Exiting...");
                    return;
                }

                Console.WriteLine("\n[Loading questions from database and logging access...]");
                QuestionList loadedQuestions = TxtReader.LoadQuestions(questionsFilePath, userExam.ExamQuestions.LogFilePath);

                if (loadedQuestions.Count == 0)
                {
                    Console.WriteLine(" There are no questions in the file!");
                    Console.ReadKey();
                    return;
                }

                foreach (var q in loadedQuestions)
                {
                    AnswerList correctAnswers = new AnswerList();
                    foreach (var ans in q.AnsChoices)
                    {
                        if (ans.IsCorrect) correctAnswers.Add(ans);
                    }
                    userExam.AddQuestionToExam(q, correctAnswers);
                    userExam.NumberOfQuestions++;
                }
                userExam.ExamStartedEvent += currentStudent.OnExamStarted;
                Console.WriteLine("\n--- Students were notified ---");
                userExam.Mode = ExamMode.Starting;
                Console.WriteLine("==================================================\n");
                userExam.ShowExam();
            }
            else
            {
                Console.WriteLine("Invalid entry. Exiting...");
            }
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
