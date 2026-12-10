using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace TextAnalyzerApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"D:\SoftwareEngineering\Lab_2(5-6)\Lab-2(5-6)\Lab-2(5-6)\aboutbus.txt";
            string sampleText;

            try
            {
                sampleText = File.ReadAllText(filePath);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Ошибка: файл не найден по пути: {filePath}");
                return;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при чтении файла: {ex.Message}");
                return;
            }

            // Парсинг исходного текста
            Text original = TextParser.ParseText(sampleText);
            Text text = CloneText(original);

            bool isRussian = DetectLanguage(sampleText);

            Console.WriteLine("\n=== Загруженный текст (предложения) ===");
            for (int i = 0; i < text.Sentences.Count; i++)
                Console.WriteLine($"{i}: {text.Sentences[i]}");

            while (true)
            {
                Console.WriteLine("\n    Меню (0 - выход)");
                Console.WriteLine("1 - Показать предложения по возрастанию количества слов");
                Console.WriteLine("2 - Показать предложения по возрастанию длины предложения");
                Console.WriteLine("3 - Вопросительные предложения: уникальные слова заданной длины");
                Console.WriteLine("4 - Удалить из текста слова заданной длины, начинающиеся с согласной");
                Console.WriteLine("5 - В некотором предложении заменить слова заданной длины на подстроку");
                Console.WriteLine("6 - Удалить стоп-слова (файлы stopwords_en/ru)");
                Console.WriteLine("7 - Экспортировать текст в XML");
                Console.Write("Выбор: ");

                var choice = Console.ReadLine();
                if (choice == "0") break;

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\n    Предложения по возрастанию количества слов");
                        foreach (var s in text.GetSortedByWordCount())
                            Console.WriteLine($"[Слов: {s.WordCount}] -> {s}");
                        break;

                    case "2":
                        Console.WriteLine("\n    Предложения по возрастанию длины предложения");
                        foreach (var s in text.GetSortedByLength())
                            Console.WriteLine($"[Длина: {s.Length}] -> {s}");
                        break;

                    case "3":
                        Console.Write("Введите длину слова: ");
                        if (int.TryParse(Console.ReadLine(), out int qlen3))
                        {
                            Console.WriteLine($"\n    Уникальные слова длины {qlen3} в вопросительных предложениях");
                            foreach (var w in text.GetUniqueWordsInInterrogative(qlen3)) Console.WriteLine($"- {w}");
                        }
                        else Console.WriteLine("Неверный ввод.");
                        break;

                    case "4":
                        Console.Write("Введите длину слова для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int qlen4))
                        {
                            text.RemoveWordsStartingWithConsonant(qlen4, isRussian);
                            Console.WriteLine("Слова удалены. Текст теперь:");
                            foreach (var s in text.Sentences) Console.WriteLine($"- {s}");
                        }
                        else Console.WriteLine("Неверный ввод.");
                        break;

                    case "5":
                        if (text.Sentences.Count == 0) { Console.WriteLine("Текст пуст."); break; }
                        Console.WriteLine("Доступные предложения:");
                        for (int i = 0; i < text.Sentences.Count; i++) Console.WriteLine($"{i}: {text.Sentences[i]}");
                        Console.Write("Индекс предложения: ");
                        if (!int.TryParse(Console.ReadLine(), out int idx) || idx < 0 || idx >= text.Sentences.Count) { Console.WriteLine("Неверный индекс."); break; }
                        Console.Write("Длина слова для замены: "); if (!int.TryParse(Console.ReadLine(), out int wlen)) { Console.WriteLine("Неверный ввод."); break; }
                        Console.Write("Строка-заменитель: "); string repl = Console.ReadLine() ?? string.Empty;
                        text.ReplaceWordsInSentence(idx, wlen, repl);
                        Console.WriteLine($"Предложение {idx} теперь: {text.Sentences[idx]}");
                        break;

                    case "6":
                        string def = isRussian ? @"D:\SoftwareEngineering\Lab_2(5-6)\Lab-2(5-6)\Lab-2(5-6)\stopwords_ru.txt" : @"D:\SoftwareEngineering\Lab_2(5-6)\Lab-2(5-6)\Lab-2(5-6)\stopwords_en.txt";
                        Console.Write($"Путь к файлу стоп-слов (Enter - {def}): ");
                        string inPath = Console.ReadLine();
                        string swPath = string.IsNullOrWhiteSpace(inPath) ? def : inPath;
                        var set = LoadStopwords(swPath);
                        if (set.Count > 0)
                        {
                            text.RemoveStopWords(set);
                            Console.WriteLine("Стоп-слова удалены. Текст теперь:");
                            foreach (var s in text.Sentences) Console.WriteLine($"- {s}");
                        }
                        break;

                    case "7":
                        Console.Write("Путь для сохранения XML (Enter - text_output.xml): ");
                        string xmlIn = Console.ReadLine();
                        string xmlPath = string.IsNullOrWhiteSpace(xmlIn) ? "text_output.xml" : xmlIn;
                        text.SaveToXml(xmlPath);
                        Console.WriteLine($"Сохранено: {Path.GetFullPath(xmlPath)}");
                        break;

                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }

                Console.WriteLine("\nНажмите Enter для продолжения..."); Console.ReadLine();
            }
        }

        static Text CloneText(Text src)
        {
            using (var ms = new MemoryStream())
            {
                var xs = new XmlSerializer(typeof(Text));
                xs.Serialize(ms, src);
                ms.Position = 0;
                return (Text)xs.Deserialize(ms);
            }
        }

        static bool DetectLanguage(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            foreach (var c in text) if (c >= '\u0400' && c <= '\u04FF') return true;
            return false;
        }

        static ISet<string> LoadStopwords(string filePath)
        {
            var stopwords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                if (!File.Exists(filePath)) { Console.WriteLine($"Файл со стоп-словами не найден: {filePath}"); return stopwords; }
                var lines = File.ReadAllLines(filePath);
                foreach (var line in lines) { string w = line.Trim().ToLower(); if (!string.IsNullOrEmpty(w)) stopwords.Add(w); }
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка при загрузке стоп-слов: {ex.Message}"); }
            return stopwords;
        }
    }
}
