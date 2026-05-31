namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter folder path: ");
            string folderPath = Console.ReadLine();

            if (!Directory.Exists(folderPath))
            {
                Console.WriteLine("Folder not found!");
                return;
            }

            // Отримуємо файли у всіх підпапках
            string[] allFiles = Directory.GetFiles(
                folderPath,
                "*.*",
                SearchOption.AllDirectories);

            if (allFiles.Length == 0)
            {
                Console.WriteLine("No files found.");
                return;
            }

            // Шукаємо найбільший
            FileInfo largest = null;

            foreach (string filePath in allFiles)
            {
                FileInfo fi = new FileInfo(filePath);

                if (largest == null || fi.Length > largest.Length)
                    largest = fi;
            }

            // Виводимо результат
            Console.WriteLine("\n=== Largest File Found ===");
            Console.WriteLine($"Name: {largest.Name}");
            Console.WriteLine($"Size: {largest.Length:N0} bytes " +
                              $"({largest.Length / 1024.0 / 1024.0:F2} MB)");
            Console.WriteLine($"Path: {largest.FullName}");
        }
    }
}
