namespace Question
{
    public class ChooseAllQuestion : Question
    {
        public ChooseAllQuestion(string header, string body, int marks)
            : base(header, body, marks)
        {
        }
        public override void Display()
        {
            Console.WriteLine(this.ToString());
            Console.WriteLine(" (More than one answer accepted!!)");
            AnsChoices.PrintAnswers();
            Console.WriteLine();
        }
        public override object Clone()
        {
            var clone = new ChooseAllQuestion(this.Header, this.Body, this.Marks);
            foreach (var answer in this.AnsChoices)
            {
                clone.AnsChoices.Add(new Answer(answer.TextAnswer, answer.IsCorrect));
            }
            return clone;
        }
    }
}
