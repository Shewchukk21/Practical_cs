namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;

         
            string projectDir = Path.GetFullPath(
                Path.Combine(baseDir, "..", "..", ".."));

            string inputPath = Path.Combine(projectDir, "story.txt");
            string outputPath = Path.Combine(projectDir, "report.txt");
      
            if (!File.Exists(inputPath))
                {
                    File.WriteAllText(inputPath,
                        "Hello world this is a test.\n" +
                        "Second line with more words.\n" +
                        "Third line here.");
                }

                int lineCount = 0;
                int wordCount = 0;
                int charCount = 0;

                // Читаємо через StreamReader
                using (StreamReader reader = new StreamReader(inputPath))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        lineCount++;
                        charCount += line.Length;

                        // Рахуємо слова — розбиваємо по пробілах
                        string[] words = line.Split(
                            new char[] { ' ', '\t', '\r', '\n' },
                            StringSplitOptions.RemoveEmptyEntries);
                        wordCount += words.Length;
                    }
                }

                // Формуємо звіт
                string report =
                    $"=== Text Analysis Report ===\n" +
                    $"File: {inputPath}\n" +
                    $"Lines:      {lineCount}\n" +
                    $"Words:      {wordCount}\n" +
                    $"Characters: {charCount}\n" +
                    $"Generated:  {DateTime.Now}";

                // Записуємо через StreamWriter
                using (StreamWriter writer = new StreamWriter(outputPath))
                {
                    writer.Write(report);
                }

                Console.WriteLine(report);
                Console.WriteLine($"\nReport saved to: {outputPath}");
            }
        }
    }

