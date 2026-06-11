namespace Task_1
{
    delegate string TextOperation(string line);

    class Program
    {
        // Операція 1: переведення рядка у UPPERCASE
        static string ToUpperCase(string line) => line.ToUpper();

        // Операція 2: підрахунок кількості символів у рядку
        static string CountChars(string line) => $"Кількість символів: {line.Length} | Рядок: \"{line}\"";

        // Операція 3: підрахунок кількості слів у рядку
        static string CountWords(string line)
        {
            int count = line.Trim() == "" ? 0 : line.Trim().Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
            return $"Кількість слів: {count} | Рядок: \"{line}\"";
        }

        // Метод ProcessFile: читає текст, виконує операцію, дописує результат
        static void ProcessFile(string inputPath, string outputPath, TextOperation operation, string operationName)
        {
            string[] lines = File.ReadAllLines(inputPath);

            using StreamWriter writer = new StreamWriter(outputPath, append: true);
            writer.WriteLine($"=== Операція: {operationName} ===");

            foreach (string line in lines)
            {
                string result = operation(line);
                writer.WriteLine(result);
            }

            writer.WriteLine();
        }

        static void Main()
        {
            string input = "textPD23.txt";
            string output = "resultPD23.txt";

            // Очищаємо вихідний файл перед записом
            File.WriteAllText(output, "");

            // Виклик ProcessFile 3 рази з різними операціями
            ProcessFile(input, output, ToUpperCase, "UPPERCASE");
            ProcessFile(input, output, CountChars, "Кількість символів");
            ProcessFile(input, output, CountWords, "Кількість слів");

            Console.WriteLine("Готово! Результати записано у " + output);
        }
    }
}