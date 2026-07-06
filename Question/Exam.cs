namespace Question
{
    public enum ExamMode { Queued, Starting, Finished }

    public abstract class Exam
    {
        public int TimeInMinutes { get; set; }
        public int NumberOfQuestions { get; set; }
        public Subject ExamSubject { get; set; }
        public QuestionList ExamQuestions { get; set; }
        public Dictionary<Question, AnswerList> QuestionAnswerDictionary { get; set; }
        public delegate void ExamNotificationHandler(string message);
        public event ExamNotificationHandler ExamStartedEvent;

        private ExamMode modechange;
        public ExamMode Mode
        {
            get => modechange;
            set
            {
                modechange = value;
                if (modechange == ExamMode.Starting)
                {
                    ExamStartedEvent?.Invoke($"The exam for {ExamSubject.SubjectName} has started!");
                }
            }
        }
        public Exam(int timeInMinutes, int numberOfQuestions, Subject examSubject, string logFilePath)
        {
            TimeInMinutes = timeInMinutes;
            NumberOfQuestions = numberOfQuestions;
            ExamSubject = examSubject;
            Mode = ExamMode.Queued;
            ExamQuestions = new QuestionList(logFilePath);
            QuestionAnswerDictionary = new Dictionary<Question, AnswerList>();
        }
        public void AddQuestionToExam(Question q, AnswerList correctAnswers)
        {
            ExamQuestions.Add(q);
            QuestionAnswerDictionary.Add(q, correctAnswers);
        }
        public abstract void ShowExam();
    }
}
