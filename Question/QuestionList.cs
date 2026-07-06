using System.Collections.ObjectModel;

namespace Question
{
    public class QuestionList : Collection<Question>
    {
        public string LogFilePath { get; set; }

        public QuestionList(string logFilePath)
        {
            LogFilePath = logFilePath;
        }

        protected override void InsertItem(int index, Question item)
        {
            base.InsertItem(index, item);

            using (StreamWriter sw = new StreamWriter(LogFilePath, append: true))
            {
                sw.WriteLine($"[{DateTime.Now}] Question has been added successfully: {item.Header} - {item.Body}");
            }
        }
    }
}
