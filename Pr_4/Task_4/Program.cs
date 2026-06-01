using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task_4
{
    enum OrderStatus { Pending, Processing, Completed }

    class Order
    {
        public int Id { get; set; }
        public OrderStatus Status { get; set; }
    }

    class Program
    {
        static void Main()
        {
            var order = new Order { Id = 1, Status = OrderStatus.Processing };

            // Без конвертера число
            var optionsDefault = new JsonSerializerOptions { WriteIndented = true };
            Console.WriteLine("Без конвертера (число):");
            Console.WriteLine(JsonSerializer.Serialize(order, optionsDefault));

            // З конвертером текст
            var optionsText = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter() }
            };
            string json = JsonSerializer.Serialize(order, optionsText);
            Console.WriteLine("\nЗ конвертером (текст):");
            Console.WriteLine(json);

            // Десеріалізація
            var restored = JsonSerializer.Deserialize<Order>(json, optionsText);
            Console.WriteLine($"\nВідновлено: Id={restored.Id}, Status={restored.Status}");
        }
    }
}