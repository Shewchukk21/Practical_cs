using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task_3
{
    class Author
    {
        public string Name { get; set; }
        public List<Book> Books { get; set; }
    }

    class Book
    {
        public string Title { get; set; }

        [JsonIgnore] // розриваємо циклічне посилання
        public Author Author { get; set; }
    }

    class Program
    {
        static void Main()
        {
            var author = new Author { Name = "Тарас Шевченко", Books = new() };

            var book1 = new Book { Title = "Кобзар", Author = author };
            var book2 = new Book { Title = "Гайдамаки", Author = author };
            author.Books.Add(book1);
            author.Books.Add(book2);

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(author, options);

            Console.WriteLine("JSON:");
            Console.WriteLine(json);

            // Десеріалізація
            var restored = JsonSerializer.Deserialize<Author>(json, options);
            Console.WriteLine($"\nАвтор: {restored.Name}");
            foreach (var b in restored.Books)
                Console.WriteLine($"  Книга: {b.Title}");
        }
    }
}
