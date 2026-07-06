namespace Question
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, int numQuestions, Subject subject, string logPath)
            : base(time, numQuestions, subject, logPath)
        { }
        public override void ShowExam()
        {
            Console.WriteLine($"--- Starting the Final Exam {ExamSubject.SubjectName} ---");

            int totalScore = 0;

            foreach (var question in ExamQuestions)
            {
                question.Display();
                Console.Write("Answer is: ");
                string userAnswer = Console.ReadLine();
                AnswerList correctAnswers = QuestionAnswerDictionary[question];
                bool isUserCorrect = false;
                foreach (var ans in correctAnswers)
                {
                    if (ans.IsCorrect && ans.TextAnswer.Equals(userAnswer, StringComparison.OrdinalIgnoreCase))
                    {
                        isUserCorrect = true;
                        break;
                    }
                }
                if (isUserCorrect)
                {
                    totalScore += question.Marks;
                }
            }
            Console.WriteLine($"\nExam Finished.");
            Console.WriteLine($"Score is: {totalScore}");
        }
    }
}
