using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    public class DamageReceivedEventArgs : EventArgs
    {
        public int Damage { get; }
        public int CurrentHP { get; }

        public DamageReceivedEventArgs(int damage, int currentHP)
        {
            Damage = damage;
            CurrentHP = currentHP;
        }
    }

    // Гравець — видавець події
    public class Player
    {
        public string Name { get; }
        public int MaxHP { get; }
        public int CurrentHP { get; private set; }

        // Оголошення події отримання урону
        public event EventHandler<DamageReceivedEventArgs>? DamageReceived;

        public Player(string name, int maxHP)
        {
            Name = name;
            MaxHP = maxHP;
            CurrentHP = maxHP;
        }

        public void TakeDamage(int damage)
        {
            if (CurrentHP <= 0)
            {
                Console.WriteLine($"[Player] {Name} вже мертвий.");
                return;
            }

            CurrentHP = Math.Max(0, CurrentHP - damage); // HP не може бути < 0
            Console.WriteLine($"\n[Player] {Name} отримав {damage} урону! HP: {CurrentHP}/{MaxHP}");

            OnDamageReceived(damage, CurrentHP);
        }

        protected virtual void OnDamageReceived(int damage, int currentHP)
        {
            DamageReceived?.Invoke(this, new DamageReceivedEventArgs(damage, currentHP));
        }
    }
}
