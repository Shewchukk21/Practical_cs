using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    public class TemperatureChangedEventArgs : EventArgs
    {
        public double Temperature { get; }

        public TemperatureChangedEventArgs(double temperature)
        {
            Temperature = temperature;
        }
    }

    // Датчик температури — видавець події
    public class TemperatureSensor
    {
        // Оголошення події
        public event EventHandler<TemperatureChangedEventArgs>? TemperatureChanged;

        private double _temperature;

        public double Temperature
        {
            get => _temperature;
            set
            {
                _temperature = value;
                OnTemperatureChanged(value); // викликаємо подію при зміні
            }
        }

        protected virtual void OnTemperatureChanged(double newTemperature)
        {
            // Повідомляємо всіх підписників
            TemperatureChanged?.Invoke(this, new TemperatureChangedEventArgs(newTemperature));
        }
    }
}
