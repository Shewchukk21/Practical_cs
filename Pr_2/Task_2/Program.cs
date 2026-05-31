namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  ЗАВДАННЯ 2 — Observer у GameDev
            // ══════════════════════════════════════════════

            Console.WriteLine("Observer у GameDev — Player HP \n\n");


            // Створити гравця
            var player = new Player("Hero", 100);

            // Створити всі ігрові системи
            var healthBar = new UIHealthBar();
            var soundSystem = new SoundSystem();
            var achievements = new AchievementSystem();
            var logger = new GameLogger();

            // Підписати системи на подію отримання урону
            player.DamageReceived += healthBar.OnDamageReceived;
            player.DamageReceived += soundSystem.OnDamageReceived;
            player.DamageReceived += achievements.OnDamageReceived;
            player.DamageReceived += logger.OnDamageReceived;

            // Нанести урон кілька разів
            int[] damageValues = { 15, 25, 20, 30, 15 };

            foreach (var dmg in damageValues)
            {
                player.TakeDamage(dmg);
            }

            Console.WriteLine("\nНатисни будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}


