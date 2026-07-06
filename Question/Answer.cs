namespace Question
{
    public class Answer
    {
        public string TextAnswer { get; set; }
        public bool IsCorrect { get; set; }
        public Answer(string textAnswer, bool isCorrect)
        {
            TextAnswer = textAnswer;
            IsCorrect = isCorrect;
        }
        public override string ToString()
        {
            return TextAnswer;
        }
    }
}
