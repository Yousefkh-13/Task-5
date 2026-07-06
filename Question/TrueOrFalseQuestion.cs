namespace Question
{
    public class TrueOrFalseQuestion : Question
    {
        public TrueOrFalseQuestion(string header, string body, int marks) : base(header, body, marks)
        {
            AnsChoices.Add(new Answer("True", false));
            AnsChoices.Add(new Answer("False", false));
        }
        public override void Display()
        {
            Console.WriteLine(this.ToString());
            AnsChoices.PrintAnswers();
            Console.WriteLine();
        }
        public override object Clone()
        {
            var clone = new TrueOrFalseQuestion(this.Header, this.Body, this.Marks);
            clone.AnsChoices.Clear();
            foreach (var answer in this.AnsChoices)
            {
                clone.AnsChoices.Add(new Answer(answer.TextAnswer, answer.IsCorrect));
            }
            return clone;
        }
    }
}

