using System.Text.Json;

namespace Task_6
{
    class Inventory
    {
        public List<string> Items { get; set; } = new();
    }

    class Player
    {
        public string Name { get; set; }
        public Inventory Inventory { get; set; }
    }

    class Program
    {
        static void Main()
        {
            var player = new Player
            {
                Name = "Герой",
                Inventory = new Inventory { Items = new() { "Меч", "Щит", "Зілля" } }
            };

            var options = new JsonSerializerOptions { WriteIndented = true };

            string json = JsonSerializer.Serialize(player, options);
            Console.WriteLine("Оригінальний JSON:");
            Console.WriteLine(json);

            // Імітуємо JSON без поля Inventory
            string brokenJson = """{ "Name": "Герой" }""";

            var loaded = JsonSerializer.Deserialize<Player>(brokenJson, options);

            // Обробка null якщо Inventory відсутній, створюємо порожній
            loaded.Inventory ??= new Inventory { Items = new() };

            Console.WriteLine($"\nГравець: {loaded.Name}");
            if (loaded.Inventory.Items.Count > 0)
                Console.WriteLine("Предмети: " + string.Join(", ", loaded.Inventory.Items));
            else
                Console.WriteLine("Інвентар порожній (Inventory був null)");
        }
    }
}