using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FileFramework
{
    // --- OOP Class 1: Responsibility - File System Operations ---
    public class FileManager
    {
        public string[] GetTextFiles(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
                throw new DirectoryNotFoundException($"Path not found: {directoryPath}");

            return Directory.GetFiles(directoryPath, "*.txt");
        }

        public string ReadFile(string filePath)
        {
            return File.ReadAllText(filePath);
        }
    }

    // --- OOP Class 2: Responsibility - Text Cleaning & Formatting ---
    public class TextProcessor
    {
        private readonly int _maxLength;
        private readonly int _charsToRemove;

        public TextProcessor(int n = int.MaxValue, int m = 0)
        {
            _maxLength = n;
            _charsToRemove = m;
        }

        public List<string> Tokenize(string text)
        {
            // Define punctuation characters to remove
            char[] punctuation = text.Where(char.IsPunctuation).Distinct().ToArray();

            // Split by whitespace and remove empty entries
            string[] rawWords = text.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            List<string> processedWords = new List<string>();

            foreach (string rawWord in rawWords)
            {
                // Clean: lowercase and remove punctuation
                string cleanWord = rawWord.ToLower().Trim(punctuation);

                if (string.IsNullOrWhiteSpace(cleanWord)) continue;

                // Version 2 Rule: If length > N, remove M characters
                if (cleanWord.Length > _maxLength)
                {
                    int newLength = Math.Max(0, cleanWord.Length - _charsToRemove);
                    cleanWord = cleanWord.Substring(0, newLength);
                }

                if (!string.IsNullOrEmpty(cleanWord))
                    processedWords.Add(cleanWord);
            }

            return processedWords;
        }
    }

    // --- OOP Class 3: Responsibility - Logic and Aggregation ---
    public class WordCounter
    {
        private readonly Dictionary<string, int> _frequencies = new Dictionary<string, int>();

        public void AddWords(IEnumerable<string> words)
        {
            foreach (var word in words)
            {
                if (_frequencies.ContainsKey(word))
                    _frequencies[word]++;
                else
                    _frequencies[word] = 1;
            }
        }

        public Dictionary<string, int> GetResults() => _frequencies;
    }

    // --- Entry Point ---
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Word Frequency Indexer ===");

            // Settings for Version 2 logic
            int N = 7; // Max length before trimming
            int M = 2; // Characters to remove

            Console.Write("Enter directory path: ");
            string path = Console.ReadLine();

            try
            {
                FileManager fileManager = new FileManager();
                TextProcessor processor = new TextProcessor(N, M);
                WordCounter counter = new WordCounter();

                string[] files = fileManager.GetTextFiles(path);
                Console.WriteLine($"Found {files.Length} files.\n");

                foreach (string file in files)
                {
                    Console.WriteLine($"Processing: {Path.GetFileName(file)}...");
                    string content = fileManager.ReadFile(file);
                    List<string> words = processor.Tokenize(content);
                    counter.AddWords(words);
                }

                // Display Results
                Console.WriteLine("\n--- Frequency Results ---");
                var results = counter.GetResults().OrderByDescending(x => x.Value);

                foreach (var entry in results)
                {
                    Console.WriteLine($"{entry.Key.PadRight(15)} : {entry.Value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}