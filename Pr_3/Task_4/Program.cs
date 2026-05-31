namespace Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter cache folder path: ");
            string cachePath = Console.ReadLine();

            if (!Directory.Exists(cachePath))
            {
                Console.WriteLine("Folder not found!");
                return;
            }

            Console.WriteLine("\nChoose method:");
            Console.WriteLine("  1 - Without recursion (SearchOption)");
            Console.WriteLine("  2 - With manual recursion");
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            int deletedCount = 0;
            long totalSize = 0;

            if (choice == "1")
            {
                CleanWithoutRecursion(cachePath, ref deletedCount, ref totalSize);
            }
            else
            {
                CleanWithRecursion(cachePath, ref deletedCount, ref totalSize);
            }

            // Звіт
            Console.WriteLine("\n=== Cache Clean Report ===");
            Console.WriteLine($"Files deleted:  {deletedCount}");
            Console.WriteLine($"Total freed:    {totalSize:N0} bytes " +
                              $"({totalSize / 1024.0 / 1024.0:F2} MB)");
        }

        // Варіант 1: без рекурсії
        static void CleanWithoutRecursion(
            string folderPath, ref int count, ref long size)
        {
            // SearchOption.AllDirectories сам обходить підпапки
            string[] files = Directory.GetFiles(
                folderPath, "*.*", SearchOption.AllDirectories);

            foreach (string filePath in files)
            {
                try
                {
                    FileInfo fi = new FileInfo(filePath);
                    size += fi.Length;
                    File.Delete(filePath);
                    count++;
                    Console.WriteLine($"  Deleted: {filePath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ERROR: {filePath} — {ex.Message}");
                }
            }
        }

        // Варіант 2: З рекурсією 
        static void CleanWithRecursion(
            string folderPath, ref int count, ref long size)
        {
            // Видаляємо файли в поточній папці
            foreach (string filePath in Directory.GetFiles(folderPath))
            {
                try
                {
                    FileInfo fi = new FileInfo(filePath);
                    size += fi.Length;
                    File.Delete(filePath);
                    count++;
                    Console.WriteLine($"  Deleted: {filePath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"  ERROR: {filePath} — {ex.Message}");
                }
            }

            // Рекурсивно обходимо підпапки
            foreach (string subDir in Directory.GetDirectories(folderPath))
            {
                CleanWithRecursion(subDir, ref count, ref size);
            }
        }
    }
}
