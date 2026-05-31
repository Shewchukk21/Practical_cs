using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    public class UIHealthBar
    {
        public void OnDamageReceived(object? sender, DamageReceivedEventArgs e)
        {
            int bars = e.CurrentHP / 5;
            string healthBar = "[" + new string('█', bars) + new string('░', 20 - bars) + "]";
            Console.WriteLine($"[UIHealthBar] HP: {healthBar} {e.CurrentHP}");
        }
    }

    public class SoundSystem
    {
        public void OnDamageReceived(object? sender, DamageReceivedEventArgs e)
        {
            Console.WriteLine("[SoundSystem] Відтворення звуку: отримання урону");

            if (e.CurrentHP <= 20)
            {
                Console.WriteLine("[SoundSystem] Відтворення звуку: КРИТИЧНИЙ СТАН!");
            }
        }
    }

    public class AchievementSystem
    {
        private bool _halfHealthAchieved = false;
        private bool _firstDeathAchieved = false;

        public void OnDamageReceived(object? sender, DamageReceivedEventArgs e)
        {
            if (e.CurrentHP <= 50 && !_halfHealthAchieved)
            {
                _halfHealthAchieved = true;
                Console.WriteLine("[AchievementSystem] Досягнення отримано: \"Half Health\"");
            }

            if (e.CurrentHP <= 0 && !_firstDeathAchieved)
            {
                _firstDeathAchieved = true;
                Console.WriteLine("[AchievementSystem] Досягнення отримано: \"First Death\"");
            }
        }
    }

    public class GameLogger
    {
        private int _logNumber = 1;

        public void OnDamageReceived(object? sender, DamageReceivedEventArgs e)
        {
            Console.WriteLine($"[GameLogger] Лог #{_logNumber++}: " +
                              $"Отримано урон = {e.Damage}, Поточне HP = {e.CurrentHP}");
        }
    }
}
