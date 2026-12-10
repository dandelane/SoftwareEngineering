using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace TextAnalyzerApp
{
    [XmlRoot("text")]
    public class Text
    {
        [XmlElement("sentence")]
        public List<Sentence> Sentences { get; set; } = new List<Sentence>();

        // 1 вывести все предложения заданного текста в порядке возрастания количества слов в предложениях
        public IEnumerable<Sentence> GetSortedByWordCount()
        {
            return Sentences.OrderBy(s => s.WordCount);
        }

        // 2 вывести все предложения заданного текста в порядке возрастания длины предложения.
        public IEnumerable<Sentence> GetSortedByLength()
        {
            return Sentences.OrderBy(s => s.Length);
        }

        // 3 во всех вопросительных предложениях текста найти слова заданной длины, не повторять одни и те же слова
        public IEnumerable<string> GetUniqueWordsInInterrogative(int length)
        {
            return Sentences
                .Where(s => s.IsInterrogative)
                .SelectMany(s => s.Words)
                .Select(w => w.Content)
                .Where(w => w.Length == length)
                .Distinct(StringComparer.OrdinalIgnoreCase);
        }

        // 4 удалить из текста все слова заданной длины, начинающиеся с согласной буквы
        public void RemoveWordsStartingWithConsonant(int length, bool isRussian)
        {
            string vowels = isRussian ? "аеёиоуыэюяАЕЁИОУЫЭЮЯ" : "aeiouAEIOU";

            foreach (var sentence in Sentences)
            {
                sentence.Tokens.RemoveAll(t => t is Word w &&
                                               w.Content.Length == length &&
                                               !vowels.Contains(w.Content[0]));
            }
        }

        // 5 в некотором предложении текста заменить слова заданной длины на указанную подстроку
        public void ReplaceWordsInSentence(int sentenceIndex, int wordLength, string replacement)
        {
            if (sentenceIndex < 0 || sentenceIndex >= Sentences.Count) return;

            var sentence = Sentences[sentenceIndex];
            for (int i = 0; i < sentence.Tokens.Count; i++)
            {
                if (sentence.Tokens[i] is Word w && w.Content.Length == wordLength)
                {
                    sentence.Tokens[i] = new Word(replacement);
                }
            }
        }

        // 6 удалить стоп-слова из текста 
        public void RemoveStopWords(ISet<string> stopWords)
        {
            foreach (var sentence in Sentences)
            {
                sentence.Tokens.RemoveAll(t => t is Word w &&
                                               stopWords.Contains(w.Content.ToLower()));
            }
        }

        // 7 экспортировать текстовый объект в XML-документ 
        public void SaveToXml(string filePath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Text));
            using (TextWriter writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, this);
            }
        }
    }
}