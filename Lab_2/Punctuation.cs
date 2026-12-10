namespace TextAnalyzerApp
{
    public class Punctuation : Token
    {
        private string content;

        public override string Content
        {
            get
            {
                return content;
            }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    content = value;
                }
            }
        }

        public Punctuation() { }
        public Punctuation(string value)
        {
            Content = value;
        }

        public override string ToString() => Content;
    }
}