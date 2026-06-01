using System.Text.Json;

namespace Task_1
{
    class TaskItem
    {
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
    }

    class Program
    {
        static List<TaskItem> tasks = new();
        const string FILE_PATH = "tasks.json";

        static void Main()
        {
            // При запуску відновлюємо стан
            if (File.Exists(FILE_PATH))
            {
                string json = File.ReadAllText(FILE_PATH);
                tasks = JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new();
                Console.WriteLine("Завдання завантажено із файлу.");
            }

            while (true)
            {
                Console.WriteLine("\n1. Додати задачу");
                Console.WriteLine("2. Змінити статус задачі");
                Console.WriteLine("3. Переглянути задачі");
                Console.WriteLine("4. Вийти");
                Console.Write("Вибір: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Назва задачі: ");
                    string title = Console.ReadLine();
                    tasks.Add(new TaskItem { Title = title, IsCompleted = false });
                }
                else if (choice == "2")
                {
                    ShowTasks();
                    Console.Write("Номер задачі для зміни статусу: ");
                    if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= tasks.Count)
                    {
                        tasks[index - 1].IsCompleted = !tasks[index - 1].IsCompleted;
                        Console.WriteLine("Статус змінено.");
                    }
                }
                else if (choice == "3")
                {
                    ShowTasks();
                }
                else if (choice == "4")
                {
                    // При виході серіалізуємо у файл
                    var options = new JsonSerializerOptions { WriteIndented = true };
                    string json = JsonSerializer.Serialize(tasks, options);
                    File.WriteAllText(FILE_PATH, json);
                    Console.WriteLine("Збережено. До побачення!");
                    break;
                }
            }
        }

        static void ShowTasks()
        {
            if (tasks.Count == 0) { Console.WriteLine("Список порожній."); return; }
            for (int i = 0; i < tasks.Count; i++)
            {
                string status = tasks[i].IsCompleted ? "✓" : "○";
                Console.WriteLine($"{i + 1}. [{status}] {tasks[i].Title}");
            }
        }
    }
}