namespace Task_2
{
    class MessagePublisher
    {
        // Event для повідомлення про відправку меседжа
        public event Action<string> MessageSent;

        // Метод Send викликає event
        public void Send(string message)
        {
            MessageSent?.Invoke(message);
        }
    }

    // Клас, який логує повідомлення у файл
    class FileLogger
    {
        private readonly string _logPath;

        public FileLogger(string logPath)
        {
            _logPath = logPath;
        }

        // Метод-обробник події
        public void OnMessageSent(string message)
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}";
            File.AppendAllText(_logPath, logEntry + Environment.NewLine);
            Console.WriteLine($"Записано у лог: {logEntry}");
        }
    }

    class Program
    {
        static void Main()
        {
            string logFile = "logPD23.txt";

            MessagePublisher publisher = new MessagePublisher();
            FileLogger logger = new FileLogger(logFile);

            // Підписка FileLogger на event MessagePublisher
            publisher.MessageSent += logger.OnMessageSent;

            Console.WriteLine("Введіть 4 повідомлення (після кожного натисніть Enter):");
            Console.WriteLine(new string('-', 50));

            for (int i = 1; i <= 4; i++)
            {
                Console.Write($"Повідомлення {i}: ");
                string input = Console.ReadLine();
                publisher.Send(input);
            }

            Console.WriteLine(new string('-', 50));
            Console.WriteLine($"Всі повідомлення збережено у файл: {logFile}");
        }
    }
}