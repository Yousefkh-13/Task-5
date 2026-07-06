namespace Question
{
    internal class TxtReader
    {
        public static QuestionList LoadQuestions(string filePath, string logPath)
        {
            QuestionList list = new QuestionList(logPath);

            if (!File.Exists(filePath))
            {
                Console.WriteLine("Error: External question file not found!");
                return list;
            }
            using (StreamReader sr = new StreamReader(filePath))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] parts = line.Split('*');
                    string type = parts[0];
                    string header = parts[1];
                    string body = parts[2];
                    int marks = int.Parse(parts[3]);

                    if (type == "TF")
                    {
                        string correctAns = parts[4];
                        var q = new TrueOrFalseQuestion(header, body, marks);

                        foreach (var ans in q.AnsChoices)
                        {
                            if (ans.TextAnswer.Equals(correctAns, StringComparison.OrdinalIgnoreCase)) ans.IsCorrect = true;
                        }
                        list.Add(q);
                    }
                    else if (type == "MC1")
                    {
                        var q = new ChooseOneQuestion(header, body, marks);
                        string correctAns = parts[parts.Length - 1];

                        for (int i = 4; i < parts.Length - 1; i++)
                        {
                            q.AnsChoices.Add(new Answer(parts[i], parts[i].Equals(correctAns, StringComparison.OrdinalIgnoreCase)));
                        }
                        list.Add(q);
                    }
                    else if (type == "MCA")
                    {
                        var q = new ChooseAllQuestion(header, body, marks);
                        string allCorrectAnswersRaw = parts[parts.Length - 1];

                        List<string> correctList = new List<string>(allCorrectAnswersRaw.Split(','));

                        for (int i = 4; i < parts.Length - 1; i++)
                        {
                            bool isCorrect = correctList.Contains(parts[i]);
                            q.AnsChoices.Add(new Answer(parts[i], correctList.Contains(parts[i])));
                        }
                        list.Add(q);
                    }
                }
            }
            return list;
        }
    }
}
