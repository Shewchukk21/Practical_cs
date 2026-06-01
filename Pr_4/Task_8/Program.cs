using System.Text.Json;

namespace Task_8
{
    class Config
    {
        public string AppName { get; set; }
        public int Version { get; set; }
    }

    class Program
    {
        static void Main()
        {
            // Записуємо пошкоджений JSON для тесту
            File.WriteAllText("config.json", "{ це не валідний json!!!");

            var config = LoadConfig("config.json");
            Console.WriteLine($"\nAppName: {config.AppName}");
            Console.WriteLine($"Version: {config.Version}");
        }

        static Config LoadConfig(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    Console.WriteLine("Файл не знайдено. Використовується конфіг за замовчуванням.");
                    return new Config { AppName = "MyApp", Version = 1 };
                }

                string json = File.ReadAllText(path);
                var config = JsonSerializer.Deserialize<Config>(json);
                Console.WriteLine("Конфіг успішно завантажено.");
                return config;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"Помилка JSON: {ex.Message}");
                Console.WriteLine("Використовується конфіг за замовчуванням.");
                return new Config { AppName = "MyApp", Version = 1 };
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Помилка файлу: {ex.Message}");
                return new Config { AppName = "MyApp", Version = 1 };
            }
        }
    }
}