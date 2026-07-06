namespace Question
{
    public class PracticeExam : Exam
    {
        public PracticeExam(int time, int numQuestions, Subject subject, string logPath)
        : base(time, numQuestions, subject, logPath)
        {
        }
        public override void ShowExam()
        {
            Console.WriteLine($"--- Starting the Practice Exam {ExamSubject.SubjectName} ---");
            Console.WriteLine($"Available time: {TimeInMinutes} minutes | Number of questions: {NumberOfQuestions}");
            Console.WriteLine("==================================================\n");
            int totalScore = 0;
            foreach (var question in ExamQuestions)
            {
                question.Display();
                Console.Write("Your answer : ");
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
                    Console.WriteLine(" Correct answer!");
                    totalScore += question.Marks;
                }
                else
                {
                    Console.WriteLine(" Incorrect answer!");
                    Console.Write("The correct answer is: ");
                    foreach (var answer in correctAnswers)
                        if (answer.IsCorrect) Console.WriteLine(answer.TextAnswer);
                }
            }
            Console.WriteLine($"\nExam Finished. Total Score: {totalScore}");
        }
    }
}
