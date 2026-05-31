namespace Task_5
{
    class Logger
    {
        //Поле делегат
        public Action<string>? LogHandler;

        //Метод який викликає делегат якщо він не null
        public void Log(string message)
        {
           
            LogHandler?.Invoke(message);
        }
    }

    class Program
    {
        static void Main()
        {
            var logger = new Logger();

            // виводимо в консоль звичайно
            logger.LogHandler = msg => Console.WriteLine("LOG: " + msg);
            logger.Log("Програма запущена");

            // тепер великими літерами
            logger.LogHandler = msg => Console.WriteLine("LOG: " + msg.ToUpper());
            logger.Log("Новий запис");

           
        }
    }
}