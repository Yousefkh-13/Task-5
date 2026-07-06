namespace Question
{
    public abstract class Question : IComparable<Question>, ICloneable
    {
        
        public string Header { get; set; }        
        public string Body { get; set; }          
        public int Marks { get; set; }             
        public AnswerList AnsChoices { get; set; }

        public Question() : this("General Question", "No body provided", 0)
        {}   

        public Question(string header, string body, int marks)
        {
            Header = header;
            Body = body;
            Marks = marks;
            AnsChoices = new AnswerList(); 
        }

        public abstract void Display();

        public override string ToString() => $"{Header} ({Marks} Marks)\n{Body}";
        
        public override bool Equals(object obj)
        {
            if (obj is Question other)
            {
                return this.Body == other.Body && this.Header == other.Header && this.Marks == other.Marks;
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Header, Body, Marks);
        

        public int CompareTo(Question other)
        {
            if (other == null) return 1;
            return this.Marks.CompareTo(other.Marks);
        }

        public abstract object Clone();

    }
}
