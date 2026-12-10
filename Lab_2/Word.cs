using System.Xml.Serialization;

namespace TextAnalyzerApp
{
    public class Word : Token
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
                // Защита данных: принимаем только непустые значения
                if (!string.IsNullOrEmpty(value))
                {
                    content = value;
                }
            }
        }

        // Конструктор по умолчанию (обязателен для сериализации)
        public Word() { }

        // Конструктор с параметром
        public Word(string value)
        {
            Content = value;
        }

        public override string ToString() => Content;
    }
}
