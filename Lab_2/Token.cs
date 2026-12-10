using System.Xml.Serialization;

namespace TextAnalyzerApp
{
    // Указываем типы-наследники для корректной XML-сериализации
    [XmlInclude(typeof(Word))]
    [XmlInclude(typeof(Punctuation))]
    public abstract class Token
    {
        public abstract string Content { get; set; }
    }
}