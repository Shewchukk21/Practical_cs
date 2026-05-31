namespace Task_5
{
    internal class Program
    {
        // Лічильники
        static int folderCount = 0;
        static int fileCount = 0;
        static long totalSize = 0;
        static FileInfo largestFile = null;

        static void Main(string[] args)
        {
            // Отримуємо шлях: з аргументу або вводимо вручну
            string rootPath;

            if (args.Length > 0)
            {
                rootPath = args[0];
            }
            else
            {
                Console.Write("Enter folder path: ");
                rootPath = Console.ReadLine();
            }

            if (!Directory.Exists(rootPath))
            {
                Console.WriteLine($"Error: folder '{rootPath}' not found.");
                return;
            }

            // Аналізуємо рекурсивно
            AnalyzeFolder(rootPath);

            // Виводимо результат
            double totalMB = totalSize / 1024.0 / 1024.0;

            Console.WriteLine($"\n=== File Analyzer: {rootPath} ===");
            Console.WriteLine($"Folders:      {folderCount}");
            Console.WriteLine($"Files:        {fileCount}");
            Console.WriteLine($"Total size:   {totalMB:F2} MB");

            if (largestFile != null)
                Console.WriteLine($"Largest file: {largestFile.Name} " +
                                  $"({largestFile.Length / 1024.0 / 1024.0:F2} MB)");
            else
                Console.WriteLine("Largest file: —");
        }

        static void AnalyzeFolder(string folderPath)
        {
            // Файли в поточній папці
            try
            {
                foreach (string filePath in Directory.GetFiles(folderPath))
                {
                    FileInfo fi = new FileInfo(filePath);
                    fileCount++;
                    totalSize += fi.Length;

                    if (largestFile == null || fi.Length > largestFile.Length)
                        largestFile = fi;
                }

                // Рекурсивно — підпапки
                foreach (string subDir in Directory.GetDirectories(folderPath))
                {
                    folderCount++;
                    AnalyzeFolder(subDir);  
                }
            }
            catch (UnauthorizedAccessException)
            {
                // Пропускаємо папки без доступу
            }
        }
    }
}
