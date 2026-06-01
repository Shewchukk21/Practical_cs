using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task_5
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(Dog), "dog")]
    [JsonDerivedType(typeof(Cat), "cat")]
    abstract class Animal
    {
        public string Name { get; set; }
    }

    class Dog : Animal
    {
        public int BarkVolume { get; set; }
    }

    class Cat : Animal
    {
        public int Lives { get; set; }
    }

    class Program
    {
        static void Main()
        {
            var animals = new List<Animal>
        {
            new Dog { Name = "Рекс",   BarkVolume = 9 },
            new Cat { Name = "Мурчик", Lives = 7 },
            new Dog { Name = "Барон",  BarkVolume = 5 }
        };

            var options = new JsonSerializerOptions { WriteIndented = true };

            string json = JsonSerializer.Serialize(animals, options);
            Console.WriteLine("JSON:");
            Console.WriteLine(json);

            // Десеріалізація — типи збережені
            var restored = JsonSerializer.Deserialize<List<Animal>>(json, options);
            Console.WriteLine("\nПісля десеріалізації:");
            foreach (var a in restored)
            {
                if (a is Dog d) Console.WriteLine($"  Собака: {d.Name}, гавкіт: {d.BarkVolume}");
                if (a is Cat c) Console.WriteLine($"  Кіт: {c.Name}, життів: {c.Lives}");
            }
        }
    }
}
