using System.Text.RegularExpressions;

namespace TextAnalyzerApp
{
    public class TextParser
    {
        public static Text ParseText(string rawText)
        {
            Text textObj = new Text();

            // текст на предложения
            string[] rawSentences = Regex.Split(rawText, @"(?<=[.!?])\s+");

            foreach (var rawSentence in rawSentences)
            {
                if (string.IsNullOrWhiteSpace(rawSentence)) continue;

                Sentence sentence = new Sentence();

                // слова и знаки препинания
                MatchCollection matches = Regex.Matches(rawSentence, @"[\w']+|[.,!?;:]");

                foreach (Match match in matches)
                {
                    string value = match.Value;
                    if (Regex.IsMatch(value, @"[\w']+"))
                    {
                        sentence.Tokens.Add(new Word(value));
                    }
                    else
                    {
                        sentence.Tokens.Add(new Punctuation(value));
                    }
                }

                if (sentence.Tokens.Count > 0)
                {
                    textObj.Sentences.Add(sentence);
                }
            }

            return textObj;
        }
    }
}