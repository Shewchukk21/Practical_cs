using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    public class Display
    {
        public void OnTemperatureChanged(object? sender, TemperatureChangedEventArgs e)
        {
            Console.WriteLine($"[Display] Поточна температура: {e.Temperature}°C");
        }
    }

    // Підписник 2: Кондиціонер — реагує на діапазони температури
    public class AirConditioner
    {
        public void OnTemperatureChanged(object? sender, TemperatureChangedEventArgs e)
        {
            if (e.Temperature < 17)
            {
                Console.WriteLine("[AirConditioner] Режим: ОБІГРІВ увімкнено ");
            }
            else if (e.Temperature >= 17 && e.Temperature <= 25)
            {
                Console.WriteLine("[AirConditioner] Режим: ВИМКНЕНО ");
            }
            else
            {
                Console.WriteLine("[AirConditioner] Режим: ОХОЛОДЖЕННЯ увімкнено ❄️");
            }
        }
    }

    // Підписник 3: Система безпеки — контролює небезпечні температури
    public class SecuritySystem
    {
        public void OnTemperatureChanged(object? sender, TemperatureChangedEventArgs e)
        {
            if (e.Temperature > 40)
            {
                Console.WriteLine("[SecuritySystem]   НЕБЕЗПЕКА: Перегрів системи!");
            }
            else if (e.Temperature < 5)
            {
                Console.WriteLine("[SecuritySystem]  ПОПЕРЕДЖЕННЯ: Ризик замерзання систем!");
            }
        }
    }
}
