namespace Question
{
    public class AnswerList : List<Answer>
    {
        public void PrintAnswers()
        {
            int count = 1;
            foreach (var answer in this)
            {
                Console.WriteLine($"{count}- {answer.TextAnswer}");
                count++;
            }
        }
    }
}
