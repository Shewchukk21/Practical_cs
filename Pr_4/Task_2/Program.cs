using System.Text.Json;

namespace Task_2
{
    class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public double AverageScore { get; set; }
    }

    class Program
    {
        static void Main()
        {
            var students = new List<Student>
        {
            new Student { Name = "Олег Коваль",    Age = 20, AverageScore = 4.5 },
            new Student { Name = "Марія Шевченко", Age = 21, AverageScore = 3.8 },
            new Student { Name = "Іван Мельник",   Age = 19, AverageScore = 4.9 },
            new Student { Name = "Анна Бондар",    Age = 22, AverageScore = 4.1 },
            new Student { Name = "Дмитро Лисенко", Age = 20, AverageScore = 3.5 }
        };

            var options = new JsonSerializerOptions { WriteIndented = true };

            // Серіалізація
            string json = JsonSerializer.Serialize(students, options);
            File.WriteAllText("students.json", json);
            Console.WriteLine("Збережено у students.json\n");

            // Десеріалізація
            string jsonFromFile = File.ReadAllText("students.json");
            var loaded = JsonSerializer.Deserialize<List<Student>>(jsonFromFile);

            Console.WriteLine("Список після десеріалізації:");
            foreach (var s in loaded)
                Console.WriteLine($"  {s.Name}, вік: {s.Age}, бал: {s.AverageScore}");
        }
    }
}
