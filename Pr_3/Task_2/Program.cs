namespace Task_2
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

            Console.WriteLine($"\n=== Folder Inspector: {folderPath} ===\n");

            // Підпапки
            string[] subDirs = Directory.GetDirectories(folderPath);
            Console.WriteLine($"[SUBFOLDERS] ({subDirs.Length} found)");

            foreach (string dir in subDirs)
            {
                Console.WriteLine($"   {Path.GetFileName(dir)}");
            }

            // Файли
            string[] files = Directory.GetFiles(folderPath);
            Console.WriteLine($"\n[FILES] ({files.Length} found)");
            Console.WriteLine($"{"Name",-30} {"Size (bytes)",15} {"Created",25}");
            Console.WriteLine(new string('-', 72));

            foreach (string filePath in files)
            {
                FileInfo fi = new FileInfo(filePath);
                Console.WriteLine(
                    $"{fi.Name,-30} {fi.Length,15:N0} {fi.CreationTime,25}");
            }
        }
    }
}
