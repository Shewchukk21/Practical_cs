using System.Text.Json;

namespace Task_7
{
    class Player
    {
        public string Name { get; set; }
        public int Level { get; set; } = 1;
    }

    class Program
    {
        static void Main()
        {
            // Старий JSON поля Level не існує
            string oldJson = """{ "Name": "Воїн" }""";

            var options = new JsonSerializerOptions { WriteIndented = true };
            var player = JsonSerializer.Deserialize<Player>(oldJson, options);

            // Level не було в JSON отримає значення за замовчуванням = 1
            Console.WriteLine($"Ім'я: {player.Name}");
            Console.WriteLine($"Рівень: {player.Level}");

            // Зберігаємо вже з новим полем
            string newJson = JsonSerializer.Serialize(player, options);
            Console.WriteLine("\nОновлений JSON:");
            Console.WriteLine(newJson);
        }
    }
}