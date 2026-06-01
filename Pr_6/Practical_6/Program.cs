namespace Practical_6
{
    class Program
    {
        // Спільні змінні між потоками
        static int counter = 0;
        static bool isPaused = false;
        static bool isRunning = true;

        // Об'єкт для блокування забезпечує потокобезпечність
        static readonly object lockObj = new object();

        static ConsoleColor[] colors = {
        ConsoleColor.White,
        ConsoleColor.Cyan,
        ConsoleColor.Green,
        ConsoleColor.Yellow,
        ConsoleColor.Magenta
    };
        static int colorIndex = 0;

        static void Main()
        {
            Console.WriteLine("Запуск програми...");
            Console.WriteLine("P = пауза | R = скинути | C = колір | Q = вийти\n");

            // Створюємо фоновий потік для обробки клавіш
            Thread keyThread = new Thread(KeyListener);
            keyThread.IsBackground = true; // завершиться разом з програмою
            keyThread.Start();

            // Основний потік лічильник
            while (isRunning)
            {
                Thread.Sleep(1000); 

                if (!isRunning) break;

                lock (lockObj)
                {
                    if (!isPaused)
                    {
                        counter++;
                        Console.ForegroundColor = colors[colorIndex];
                        Console.WriteLine($"Counter: {counter}");
                        Console.ResetColor();
                    }
                }
            }

            Console.ResetColor();
            Console.WriteLine("\nПрограму завершено.");
        }

        // Цей метод працює у окремому потоці
        static void KeyListener()
        {
            while (isRunning)
            {
                // ReadKey не блокує основний потік він у своєму потоці
                ConsoleKeyInfo key = Console.ReadKey(intercept: true); // intercept: true не виводить символ

                lock (lockObj)
                {
                    switch (key.Key)
                    {
                        case ConsoleKey.P:
                            isPaused = !isPaused;
                            string status = isPaused ? "Пауза" : "Продовження";
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine($"\n[{status}]\n");
                            Console.ResetColor();
                            break;

                        case ConsoleKey.R:
                            counter = 0;
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine("\n[Лічильник скинуто]\n");
                            Console.ResetColor();
                            break;

                        case ConsoleKey.C:
                            colorIndex = (colorIndex + 1) % colors.Length;
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine($"\n[Колір змінено на {colors[colorIndex]}]\n");
                            Console.ResetColor();
                            break;

                        case ConsoleKey.Q:
                            isRunning = false;
                            Console.ForegroundColor = ConsoleColor.DarkGray;
                            Console.WriteLine("\n[Завершення...]\n");
                            Console.ResetColor();
                            break;
                    }
                }
            }
        }
    }
}