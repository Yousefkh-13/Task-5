namespace Question
{
    public class ChooseOneQuestion : Question
    {
        public ChooseOneQuestion(string header, string body, int marks)
            : base(header, body, marks)
        { }
        public override void Display()
        {
            Console.WriteLine(this.ToString());
            AnsChoices.PrintAnswers();
            Console.WriteLine();
        }
        public override object Clone()
        {
            var clone = new ChooseOneQuestion(this.Header, this.Body, this.Marks);
            foreach (var answer in this.AnsChoices)
            {
                clone.AnsChoices.Add(new Answer(answer.TextAnswer, answer.IsCorrect));
            }
            return clone;
        }
    }
}
