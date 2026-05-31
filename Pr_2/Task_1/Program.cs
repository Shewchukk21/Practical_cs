namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Клімат-контроль розумного будинку\n\n");


            // 1. Створити датчик температури
            var sensor = new TemperatureSensor();

            // 2. Створити всі системи
            var display = new Display();
            var airConditioner = new AirConditioner();
            var security = new SecuritySystem();

            // 3. Підписати системи на подію
            sensor.TemperatureChanged += display.OnTemperatureChanged;
            sensor.TemperatureChanged += airConditioner.OnTemperatureChanged;
            sensor.TemperatureChanged += security.OnTemperatureChanged;

            // 4. Послідовно встановити кілька температур
            double[] temperatures = { 22.0, 10.0, 30.0, 3.0, 45.0 };

            foreach (var temp in temperatures)
            {
                Console.WriteLine($"\n--- Температура змінилася на {temp}°C ---");
                sensor.Temperature = temp;
            }
        }
    }
}
