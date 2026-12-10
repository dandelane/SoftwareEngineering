using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using System.Text;

namespace TextAnalyzerApp
{
    public class Sentence
    {
        [XmlElement("word", typeof(Word))]
        [XmlElement("punctuation", typeof(Punctuation))]
        public List<Token> Tokens { get; set; } = new List<Token>();

        [XmlIgnore]
        public IEnumerable<Word> Words => Tokens.OfType<Word>();

        [XmlIgnore]
        public bool IsInterrogative => Tokens.LastOrDefault() is Punctuation p && p.Content.Contains("?");

        [XmlIgnore]
        public int WordCount => Words.Count();

        // длина предложения — сумма длин слов без учета знаков препинания
        [XmlIgnore]
        public int Length => Words.Sum(w => w.Content.Length);

        public override string ToString()
        {
            if (Tokens == null || Tokens.Count == 0) return string.Empty;
            var sb = new StringBuilder();
            Token prev = null;
            foreach (var t in Tokens)
            {
                if (t is Word)
                {
                    if (prev == null)
                        sb.Append(t.Content);
                    else
                        sb.Append(' ').Append(t.Content);
                }
                else // пунктуация
                {
                    sb.Append(t.Content);
                }
                prev = t;
            }
            return sb.ToString();
        }
    }
}
